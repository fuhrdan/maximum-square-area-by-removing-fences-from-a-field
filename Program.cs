//*****************************************************************************
//** 2975. Maximum Square Area by Removing Fences From a Field      leetcode **
//*****************************************************************************
//** Squares seek space between the fences we lay,                           **
//** Quiet distances measured in sorted array,                               **
//** Under hashing skies, shared lengths align,                              **
//** Results rise squared, or fade to minus one’s sign.                      **
//*****************************************************************************

#define MOD 1000000007
#define HASH_SIZE 100003  

typedef struct HashNode
{
    int key;
    struct HashNode* next;
} HashNode;

static int compare(const void* a, const void* b)
{
    return (*(int*)a - *(int*)b);
}

static unsigned int hash(int key)
{
    return (unsigned int)key % HASH_SIZE;
}

static void hashInsert(HashNode** table, int key)
{
    unsigned int idx;
    HashNode* node;

    idx = hash(key);

    node = table[idx];
    while (node != NULL)
    {
        if (node->key == key)
        {
            return;
        }
        node = node->next;
    }

    node = (HashNode*)malloc(sizeof(HashNode));
    node->key = key;
    node->next = table[idx];
    table[idx] = node;
}

static int hashContains(HashNode** table, int key)
{
    unsigned int idx;
    HashNode* node;

    idx = hash(key);
    node = table[idx];

    while (node != NULL)
    {
        if (node->key == key)
        {
            return 1;
        }
        node = node->next;
    }

    return 0;
}

static void freeHash(HashNode** table)
{
    int i;
    HashNode* node;
    HashNode* tmp;

    for (i = 0; i < HASH_SIZE; i++)
    {
        node = table[i];
        while (node != NULL)
        {
            tmp = node;
            node = node->next;
            free(tmp);
        }
    }
}

static HashNode** calculateDistances(int* fences, int fenceSize, int boundary)
{
    int* arr;
    int size;
    int i;
    int j;

    HashNode** table;

    table = (HashNode**)calloc(HASH_SIZE, sizeof(HashNode*));

    size = fenceSize + 2;
    arr = (int*)malloc(sizeof(int) * size);

    for (i = 0; i < fenceSize; i++)
    {
        arr[i] = fences[i];
    }

    arr[fenceSize] = 1;
    arr[fenceSize + 1] = boundary;

    qsort(arr, size, sizeof(int), compare);

    for (i = 0; i < size; i++)
    {
        for (j = 0; j < i; j++)
        {
            hashInsert(table, arr[i] - arr[j]);
        }
    }

    free(arr);
    return table;
}

int maximizeSquareArea(int m, int n, int* hFences, int hFencesSize, int* vFences, int vFencesSize) {
    HashNode** horizontal;
    HashNode** vertical;
    int maxSideLength;
    int i;
    HashNode* node;
    long long retval;

    horizontal = calculateDistances(hFences, hFencesSize, m);
    vertical = calculateDistances(vFences, vFencesSize, n);

    maxSideLength = 0;

    for (i = 0; i < HASH_SIZE; i++)
    {
        node = horizontal[i];
        while (node != NULL)
        {
            if (hashContains(vertical, node->key))
            {
                if (node->key > maxSideLength)
                {
                    maxSideLength = node->key;
                }
            }
            node = node->next;
        }
    }

    freeHash(horizontal);
    freeHash(vertical);
    free(horizontal);
    free(vertical);

    if (maxSideLength == 0)
    {
        return -1;
    }

    retval = (long long)maxSideLength * maxSideLength;
    retval %= MOD;

    return (int)retval;
}
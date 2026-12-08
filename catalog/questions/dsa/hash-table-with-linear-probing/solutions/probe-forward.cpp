#include <vector>
using namespace std;

class Solution {
public:
    vector<int> buildHashTable(vector<int>& keys) {
        int m = keys.size();
        // -1 marks an empty slot; every key is non-negative, so it never clashes with a stored key.
        vector<int> table(m, -1);
        for (int key : keys) {
            int i = key % m;
            while (table[i] != -1) {
                i = (i + 1) % m;
            }
            table[i] = key;
        }
        return table;
    }
};

class Solution {
public:
    int kthGrammar(int n, int k) {
        vector<int> row = {0};
        for (int made = 2; made <= n; made++) {
            vector<int> built;
            for (int symbol : row) {
                built.push_back(symbol);      // the first of the pair is a copy
                built.push_back(1 - symbol);  // the second is the opposite
            }
            row = built;
        }
        return row[k - 1];
    }
};

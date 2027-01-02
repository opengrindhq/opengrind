class Solution {
public:
    char nodeGender(long long n, long long k) {
        string row = "M";
        for (long long level = 2; level <= n; level++) {
            string built;
            for (char parent : row) {
                built.push_back(parent);  // the left child is the same
                built.push_back(parent == 'M' ? 'F' : 'M');  // the right child is the opposite
            }
            row = built;
        }
        return row[k - 1];
    }
};

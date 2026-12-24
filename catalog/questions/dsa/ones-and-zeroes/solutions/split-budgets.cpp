class Solution {
public:
    int findMaxForm(vector<string>& strs, int m, int n) {
        // best[z][o]: the most strings that fit in z zeros and o ones, using the strings seen so far.
        vector<vector<int>> best(m + 1, vector<int>(n + 1, 0));
        for (const string& s : strs) {
            int zeros = (int)count(s.begin(), s.end(), '0');
            int ones = (int)s.size() - zeros;
            // Going down on both limits keeps each string to one use: the boxes it reads are not updated yet.
            for (int z = m; z >= zeros; z--) {
                int leftZeros = z - zeros;
                for (int o = n; o >= ones; o--) {
                    int leftOnes = o - ones;
                    int leave = best[z][o];
                    int rest = best[leftZeros][leftOnes];
                    int take = rest + 1;
                    if (take > leave) best[z][o] = take;
                }
            }
        }
        return best[m][n];
    }
};

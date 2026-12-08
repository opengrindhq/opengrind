#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxRemovals(string source, string pattern, vector<int>& targetIndices) {
        const int INF = 1000000000;
        int n = (int)source.size();
        vector<int> allowed(n, 0);
        for (int i : targetIndices) {
            allowed[i] = 1;
        }
        // best[k]: fewest allowed indexes used to read the first k characters of the pattern, from the source so far.
        vector<int> best(n + 1, 0);
        for (char ch : pattern) {
            // Reading this character at index i costs one more when i is an allowed index.
            vector<int> step(n, INF);
            for (int i = 0; i < n; i++) {
                if (source[i] == ch && best[i] < INF) {
                    step[i] = best[i] + allowed[i];
                }
            }
            vector<int> next(n + 1, INF);
            for (int i = 0; i < n; i++) {
                next[i + 1] = min(next[i], step[i]);
            }
            best = next;
        }
        return (int)targetIndices.size() - best[n];
    }
};

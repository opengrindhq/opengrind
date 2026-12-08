#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sumPrefixScores(vector<string>& words) {
        // Node 0 is the root. next[node][letter] is the child, or -1; count[node] is the words through it.
        vector<array<int, 26>> next(1);
        vector<int> count(1, 0);
        next[0].fill(-1);
        for (const string& word : words) {
            int node = 0;
            for (char c : word) {
                int idx = c - 'a';
                if (next[node][idx] == -1) {
                    next[node][idx] = (int)next.size();
                    next.push_back({});
                    next.back().fill(-1);
                    count.push_back(0);
                }
                node = next[node][idx];
                count[node]++;
            }
        }
        vector<int> answer;
        for (const string& word : words) {
            int node = 0, total = 0;
            for (char c : word) {
                node = next[node][c - 'a'];
                total += count[node];
            }
            answer.push_back(total);
        }
        return answer;
    }
};

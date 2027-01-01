#include <vector>
using namespace std;

class Solution {
public:
    vector<int> colorTheArray(int n, vector<vector<int>>& queries) {
        vector<int> colors(n, 0);
        int samePairs = 0;
        vector<int> answer;
        // 1 when cells j and j + 1 both exist, both are colored and their colors match.
        auto matched = [&](int j) {
            return (j >= 0 && j < n - 1 && colors[j] != 0 && colors[j] == colors[j + 1]) ? 1 : 0;
        };
        for (auto& query : queries) {
            int index = query[0], color = query[1];
            // Only the pairs that touch the painted cell can change: at most two.
            int lost = matched(index - 1) + matched(index);
            colors[index] = color;
            int gained = matched(index - 1) + matched(index);
            samePairs += gained - lost;
            answer.push_back(samePairs);
        }
        return answer;
    }
};

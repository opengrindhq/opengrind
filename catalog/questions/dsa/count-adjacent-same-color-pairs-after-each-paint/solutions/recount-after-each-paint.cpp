#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> colorTheArray(int n, vector<vector<int>>& queries) {
        vector<int> colors(n, 0);
        vector<int> answer;
        for (auto& query : queries) {
            int index = query[0], color = query[1];
            colors[index] = color;
            // One entry for each pair (j, j + 1): 1 when both cells are colored and their colors match.
            vector<int> matches;
            for (int j = 0; j < n - 1; j++) {
                matches.push_back(colors[j] != 0 && colors[j] == colors[j + 1] ? 1 : 0);
            }
            answer.push_back(accumulate(matches.begin(), matches.end(), 0));
        }
        return answer;
    }
};

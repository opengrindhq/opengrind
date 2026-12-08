#include <algorithm>
#include <array>
#include <vector>
using namespace std;

class Solution {
public:
    int maxHeight(vector<vector<int>>& cuboids) {
        vector<array<int, 3>> boxes;
        for (auto& box : cuboids) {
            array<int, 3> sides = {box[0], box[1], box[2]};
            sort(sides.begin(), sides.end());
            boxes.push_back(sides);
        }
        sort(boxes.rbegin(), boxes.rend());
        int n = boxes.size();
        vector<int> best(n, 0);
        int answer = 0;
        for (int i = 0; i < n; i++) {
            int under = 0;
            for (int j = 0; j < i; j++) {
                if (boxes[j][0] >= boxes[i][0] && boxes[j][1] >= boxes[i][1] && boxes[j][2] >= boxes[i][2]) {
                    under = max(under, best[j]);
                }
            }
            best[i] = under + boxes[i][2];
            answer = max(answer, best[i]);
        }
        return answer;
    }
};

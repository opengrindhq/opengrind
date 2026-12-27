#include <algorithm>
#include <array>
#include <vector>
using namespace std;

class Solution {
public:
    int maxHeight(vector<vector<int>>& cuboids) {
        // Sorting each box's sides makes every turn of a box one fixed triple, smallest side first.
        vector<array<int, 3>> boxes;
        for (auto& box : cuboids) {
            array<int, 3> sides = {box[0], box[1], box[2]};
            sort(sides.begin(), sides.end());
            boxes.push_back(sides);
        }
        sort(boxes.rbegin(), boxes.rend());
        int n = boxes.size();
        vector<int> best(n, 0);  // best[i]: the tallest stack with boxes[i] on top
        int answer = 0;
        for (int i = 0; i < n; i++) {
            int a = boxes[i][0], b = boxes[i][1], c = boxes[i][2];
            int under = 0;  // the tallest stack that can hold this box
            for (int j = 0; j < i; j++) {
                if (boxes[j][0] >= a && boxes[j][1] >= b && boxes[j][2] >= c) {
                    under = max(under, best[j]);
                }
            }
            int height = under + c;
            best[i] = height;
            answer = max(answer, height);
        }
        return answer;
    }
};

#include <vector>
using namespace std;

class Solution {
public:
    void rotate(vector<vector<int>>& matrix) {
        int size = (int)matrix.size();
        for (int layer = 0; layer < size / 2; layer++) {
            int last = size - 1 - layer;
            for (int offset = 0; offset < last - layer; offset++) {
                int top = matrix[layer][layer + offset];
                matrix[layer][layer + offset] = matrix[last - offset][layer];
                matrix[last - offset][layer] = matrix[last][last - offset];
                matrix[last][last - offset] = matrix[layer + offset][last];
                matrix[layer + offset][last] = top;
            }
        }
    }
};

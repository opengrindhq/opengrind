#include <vector>
using namespace std;

class Solution {
public:
    vector<int> reverseFirstK(vector<int>& queue, int k) {
        vector<int> out;
        for (int i = 0; i < k; i++) {
            out.insert(out.begin(), queue[i]);
        }
        out.insert(out.end(), queue.begin() + k, queue.end());
        return out;
    }
};

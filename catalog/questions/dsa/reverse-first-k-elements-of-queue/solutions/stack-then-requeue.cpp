#include <vector>
using namespace std;

class Solution {
public:
    vector<int> reverseFirstK(vector<int>& queue, int k) {
        vector<int> stack(queue.begin(), queue.begin() + k);
        vector<int> out;
        while (!stack.empty()) {
            out.push_back(stack.back());
            stack.pop_back();
        }
        out.insert(out.end(), queue.begin() + k, queue.end());
        return out;
    }
};

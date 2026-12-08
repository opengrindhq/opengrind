#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> digitsTwoFive(long long limit) {
        vector<long long> result;
        vector<long long> queue = {2, 5};
        for (size_t i = 0; i < queue.size(); i++) {
            long long x = queue[i];
            if (x >= limit) continue;
            result.push_back(x);
            queue.push_back(x * 10 + 2);
            queue.push_back(x * 10 + 5);
        }
        return result;
    }
};

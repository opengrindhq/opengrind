#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> memLeak(int memory1, int memory2) {
        int second = 1;
        while (max(memory1, memory2) >= second) {
            if (memory1 >= memory2) {
                memory1 -= second;
            } else {
                memory2 -= second;
            }
            second++;
        }
        return {second, memory1, memory2};
    }
};

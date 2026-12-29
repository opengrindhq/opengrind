#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minUnhappiness(vector<int>& happiness) {
        vector<int> line = happiness;  // line[k] is the guest at slot k + 1
        int total = 0;
        for (int i = 0; i < (int)line.size(); i++) {
            total += abs(line[i] - (i + 1));
        }
        for (int last = (int)line.size() - 1; last > 0; last--) {
            for (int left = 0; left < last; left++) {
                int ahead = line[left], behind = line[left + 1];
                if (ahead > behind) {
                    int slot = left + 1, nextSlot = left + 2;
                    int before = abs(ahead - slot) + abs(behind - nextSlot);
                    int after = abs(behind - slot) + abs(ahead - nextSlot);
                    line[left] = behind;
                    line[left + 1] = ahead;
                    total += after - before;
                }
            }
        }
        return total;
    }
};

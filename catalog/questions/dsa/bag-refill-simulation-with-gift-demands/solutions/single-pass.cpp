#include <vector>
using namespace std;

class Solution {
public:
    vector<int> bagRefill(int capacity, int threshold, vector<int>& demands) {
        int current = capacity;
        vector<int> result;
        for (int demand : demands) {
            if (demand > current) {
                result.push_back(-1);
                continue;
            }
            current -= demand;
            if (current < threshold) {
                current = capacity;
            }
            result.push_back(current);
        }
        return result;
    }
};

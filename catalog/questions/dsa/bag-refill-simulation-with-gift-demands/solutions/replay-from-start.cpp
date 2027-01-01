#include <vector>
using namespace std;

class Solution {
public:
    vector<int> bagRefill(int capacity, int threshold, vector<int>& demands) {
        vector<int> result;
        for (int i = 0; i < (int)demands.size(); i++) {
            int current = capacity;
            int output = 0;
            for (int j = 0; j <= i; j++) {
                int demand = demands[j];
                if (demand > current) {
                    output = -1;
                    continue;
                }
                int left = current - demand;
                current = left;
                if (left < threshold) {
                    current = capacity;
                }
                output = current;
            }
            result.push_back(output);
        }
        return result;
    }
};

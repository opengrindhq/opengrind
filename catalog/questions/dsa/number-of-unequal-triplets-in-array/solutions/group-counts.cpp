#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int unequalTriplets(vector<int>& nums) {
        map<int, long long> count;
        for (int x : nums) {
            count[x]++;
        }
        long long one = 0, two = 0, three = 0;
        for (auto& entry : count) {
            long long c = entry.second;
            three += two * c;
            two += one * c;
            one += c;
        }
        return (int)three;
    }
};

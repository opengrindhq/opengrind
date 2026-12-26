#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int countMaxOrSubsets(vector<int>& nums) {
        map<int, int> ways;
        for (int x : nums) {
            map<int, int> grown = ways;
            for (auto [value, count] : ways) {
                int merged = value | x;
                grown[merged] += count;
            }
            grown[x] += 1;
            ways = grown;
        }
        return ways.rbegin()->second;
    }
};

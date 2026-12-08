#include <map>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int mostCommonFrequency(vector<int>& nums) {
        unordered_map<int, int> counts;
        for (int x : nums) counts[x]++;
        map<int, int> byCount;
        for (auto& p : counts) byCount[p.second]++;
        int bestF = 0, bestC = 0;
        for (auto& p : byCount) {
            if (p.second > bestC) {
                bestF = p.first;
                bestC = p.second;
            }
        }
        return bestF;
    }
};

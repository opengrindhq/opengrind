#include <vector>
using namespace std;

class Solution {
public:
    vector<int> fullBloomFlowers(vector<vector<int>>& flowers, vector<int>& people) {
        vector<int> answer;
        answer.reserve(people.size());
        for (int t : people) {
            int inBloom = 0;
            for (const auto& flower : flowers) {
                int start = flower[0], end = flower[1];
                if (start <= t && t <= end) inBloom++;  // both the first and the last day count
            }
            answer.push_back(inBloom);
        }
        return answer;
    }
};

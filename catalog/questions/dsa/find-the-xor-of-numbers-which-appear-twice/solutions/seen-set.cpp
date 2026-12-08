#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int xorOfDuplicates(vector<int>& nums) {
        unordered_set<int> seen;
        int answer = 0;
        for (int x : nums) {
            if (seen.count(x)) {
                answer ^= x;
            } else {
                seen.insert(x);
            }
        }
        return answer;
    }
};

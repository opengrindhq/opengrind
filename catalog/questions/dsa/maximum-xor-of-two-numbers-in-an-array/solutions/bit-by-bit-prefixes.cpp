#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaximumXor(vector<int>& nums) {
        int answer = 0;
        for (int bit = 30; bit >= 0; bit--) {
            answer <<= 1;
            int candidate = answer | 1;
            unordered_set<int> prefixes;
            for (int x : nums) prefixes.insert(x >> bit);
            for (int p : prefixes) {
                if (prefixes.count(p ^ candidate)) {
                    answer = candidate;
                    break;
                }
            }
        }
        return answer;
    }
};

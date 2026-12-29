#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> gcdValues(vector<int>& nums, vector<long long>& queries) {
        int top = *max_element(nums.begin(), nums.end());
        vector<long long> count(top + 1, 0), exact(top + 1, 0), running(top + 1, 0);
        for (int x : nums) count[x]++;
        // exact[g]: how many pairs of positions have a gcd of exactly g
        for (int g = top; g >= 1; g--) {
            long long together = 0;  // how many numbers are g, 2g, 3g, ...
            for (int m = g; m <= top; m += g) together += count[m];
            long long pairs = together * (together - 1) / 2;
            long long larger = 0;  // pairs already counted under 2g, 3g, ...
            for (int m = 2 * g; m <= top; m += g) larger += exact[m];
            exact[g] = pairs - larger;
        }
        // running[v]: how many pairs have a gcd of at most v
        for (int v = 1; v <= top; v++) running[v] = running[v - 1] + exact[v];
        vector<int> answer;
        answer.reserve(queries.size());
        for (long long q : queries) {
            // the first v with running[v] > q
            int found = upper_bound(running.begin(), running.end(), q) - running.begin();
            answer.push_back(found);
        }
        return answer;
    }
};

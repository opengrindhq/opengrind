#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int countSubarraysWithGcd(vector<int>& nums, int k) {
        map<int, int> running;
        int total = 0;
        for (size_t i = 0; i < nums.size(); i++) {
            int x = nums[i];
            map<int, int> nxt;
            for (map<int, int>::iterator it = running.begin(); it != running.end(); ++it) {
                int h = gcdOf(it->first, x);
                nxt[h] += it->second;
            }
            nxt[x] += 1;
            int hits = nxt.count(k) ? nxt[k] : 0;
            total += hits;
            running = nxt;
        }
        return total;
    }

private:
    static int gcdOf(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
};

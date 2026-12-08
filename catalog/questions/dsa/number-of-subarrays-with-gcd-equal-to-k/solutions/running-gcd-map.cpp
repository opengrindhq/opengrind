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
            map<int, int> next;
            for (map<int, int>::iterator it = running.begin(); it != running.end(); ++it) {
                next[gcdOf(it->first, x)] += it->second;
            }
            next[x] += 1;
            map<int, int>::iterator hit = next.find(k);
            if (hit != next.end()) {
                total += hit->second;
            }
            running = next;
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

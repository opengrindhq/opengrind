#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string largestPalindrome(int n, int k) {
        int full = (1 << k) - 1;
        auto shift = [&](int mask, int s) { return ((mask << s) | (mask >> (k - s))) & full; };

        vector<int> power(n);
        power[0] = 1 % k;
        for (int p = 1; p < n; p++) power[p] = power[p - 1] * 10 % k;
        int half = n / 2;
        vector<int> weights;
        for (int i = 0; i < half; i++) {
            int mirror = n - 1 - i;
            int weight = (power[mirror] + power[i]) % k;
            weights.push_back(weight);
        }
        if (n % 2) weights.push_back(power[half]);  // the middle digit stands alone, so it counts once
        int slots = (int)weights.size();

        // reach[j] has bit r set when the slots from j onward can add up to remainder r (mod k).
        vector<int> reach(slots + 1, 0);
        reach[slots] = 1;
        for (int row = slots - 1; row >= 0; row--) {
            int mask = 0;
            for (int d = 0; d < 10; d++) {
                int add = d * weights[row] % k;
                mask |= shift(reach[row + 1], add);
            }
            reach[row] = mask;
        }

        vector<int> digits(slots, 0);
        int total = 0;
        for (int j = 0; j < slots; j++) {
            int low = j == 0 ? 1 : 0;
            for (int d = 9; d >= low; d--) {
                int rest = (total + d * weights[j]) % k;
                int need = (k - rest) % k;  // what the later slots must add
                if ((reach[j + 1] >> need) & 1) {
                    digits[j] = d;
                    total = rest;
                    break;
                }
            }
        }

        string head;
        for (int i = 0; i < half; i++) head += char('0' + digits[i]);
        string out = head;
        if (n % 2) out += char('0' + digits[half]);
        out += string(head.rbegin(), head.rend());
        return out;
    }
};

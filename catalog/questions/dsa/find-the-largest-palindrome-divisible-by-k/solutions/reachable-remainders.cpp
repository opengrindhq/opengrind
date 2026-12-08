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
        for (int i = 0; i < half; i++) weights.push_back((power[n - 1 - i] + power[i]) % k);
        if (n % 2) weights.push_back(power[half]);
        int slots = (int)weights.size();

        vector<int> reach(slots + 1, 0);
        reach[slots] = 1;
        for (int j = slots - 1; j >= 0; j--) {
            int mask = 0;
            for (int d = 0; d < 10; d++) mask |= shift(reach[j + 1], d * weights[j] % k);
            reach[j] = mask;
        }

        vector<int> digits(slots, 0);
        int total = 0;
        for (int j = 0; j < slots; j++) {
            int low = j == 0 ? 1 : 0;
            for (int d = 9; d >= low; d--) {
                int rest = (total + d * weights[j]) % k;
                if ((reach[j + 1] >> ((k - rest) % k)) & 1) {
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

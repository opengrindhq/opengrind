class Solution {
public:
    int bulbSwitch(int n) {
        int on = 0;
        for (int bulb = 1; bulb <= n; bulb++) {
            // Round d flips this bulb when d divides it. Then round bulb / d, its partner, flips it too.
            int divisors = 0;
            int d = 0;
            while ((d + 1) * (d + 1) <= bulb) {
                d++;
                int rest = bulb % d;
                if (rest == 0) {
                    int partner = bulb / d;
                    divisors += partner == d ? 1 : 2;
                }
            }
            if (divisors % 2 == 1) {
                on++;
            }
        }
        return on;
    }
};

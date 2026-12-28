#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestNumber(string num, long long t) {
        long long rest = t;
        int need[10] = {0};
        for (int p : {2, 3, 5, 7}) {
            while (rest % p == 0) {
                rest /= p;
                need[p]++;
            }
        }
        if (rest != 1) return "-1";
        int twos = need[2], threes = need[3], fives = need[5], sevens = need[7];

        // Powers of 2 and 3 that each digit supplies. Digits 5 and 7 supply only themselves.
        int exp2[10] = {0, 0, 1, 0, 2, 0, 1, 0, 3, 0};
        int exp3[10] = {0, 0, 0, 1, 0, 0, 1, 0, 0, 2};
        const int digits23[6] = {2, 3, 4, 6, 8, 9};
        // best[x][y]: the shortest sorted digit string from 2, 3, 4, 6, 8, 9 that supplies x twos and y threes.
        vector<vector<string>> best(twos + 1, vector<string>(threes + 1, ""));
        for (int x = 0; x <= twos; x++) {
            for (int y = 0; y <= threes; y++) {
                if (x == 0 && y == 0) continue;
                // Try each digit in turn on the best string for what that digit leaves.
                vector<string> options;
                for (int d : digits23) {
                    int px = max(0, x - exp2[d]), py = max(0, y - exp3[d]);
                    if (px == x && py == y) continue;
                    string cand = best[px][py] + char('0' + d);
                    sort(cand.begin(), cand.end());
                    options.push_back(cand);
                }
                string choice = options[0];
                for (const string& s : options) {
                    if (s.size() < choice.size() || (s.size() == choice.size() && s < choice)) choice = s;
                }
                best[x][y] = choice;
            }
        }

        int length = num.size();
        vector<int> got2(length + 1, 0), got3(length + 1, 0), got5(length + 1, 0), got7(length + 1, 0);
        vector<bool> zeroFree(length + 1, true);
        for (int i = 0; i < length; i++) {
            int g = num[i] - '0';
            got2[i + 1] = got2[i] + exp2[g];
            got3[i + 1] = got3[i] + exp3[g];
            got5[i + 1] = got5[i] + (g == 5);
            got7[i + 1] = got7[i] + (g == 7);
            zeroFree[i + 1] = zeroFree[i] && g != 0;
        }

        auto fill = [&](int m, const string& base, int f5, int f7) {
            string digits = base + string(f5, '5') + string(f7, '7');
            sort(digits.begin(), digits.end());
            return string(m - (int)digits.size(), '1') + digits;
        };

        if (zeroFree[length] && got2[length] >= twos && got3[length] >= threes && got5[length] >= fives && got7[length] >= sevens)
            return num;
        for (int i = length - 1; i >= 0; i--) {
            if (!zeroFree[i]) continue;
            int room = length - i - 1;
            for (int d = num[i] - '0' + 1; d <= 9; d++) {
                int left2 = max(0, twos - got2[i] - exp2[d]);
                int left3 = max(0, threes - got3[i] - exp3[d]);
                int left5 = max(0, fives - got5[i] - (d == 5));
                int left7 = max(0, sevens - got7[i] - (d == 7));
                const string& base = best[left2][left3];
                int needed = (int)base.size() + left5 + left7;
                if (needed <= room)
                    return num.substr(0, i) + char('0' + d) + fill(room, base, left5, left7);
            }
        }
        const string& base = best[twos][threes];
        int size = max(length + 1, (int)base.size() + fives + sevens);
        return fill(size, base, fives, sevens);
    }
};

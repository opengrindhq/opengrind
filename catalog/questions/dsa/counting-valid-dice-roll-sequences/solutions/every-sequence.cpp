#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countRollSequences(int n) {
        const long long MOD = 1000000007LL;
        auto coprime = [](int a, int b) {
            while (b != 0) {
                int t = a % b;
                a = b;
                b = t;
            }
            return a == 1;
        };
        long long total = 0;
        for (int first = 1; first <= 6; first++) {
            // every valid sequence that starts with first, each one written as a string of digits
            vector<string> sequences = {string(1, char('0' + first))};
            for (int length = 2; length <= n; length++) {
                vector<string> grown;
                for (const string& rolls : sequences) {
                    int last = rolls.back() - '0';
                    int before = rolls.size() > 1 ? rolls[rolls.size() - 2] - '0' : 0;
                    for (int w = 1; w <= 6; w++) {
                        // the new roll w may not match either of the last two rolls
                        if (w == last || w == before) continue;
                        if (coprime(last, w)) grown.push_back(rolls + char('0' + w));
                    }
                }
                sequences = move(grown);
            }
            total += sequences.size();
        }
        return (int)(total % MOD);
    }
};

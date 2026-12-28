#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> splitIntoFibonacci(string num) {
        const long long LIMIT = 2147483648LL;  // 2^31
        int n = num.size();
        // Every way to place cuts in the n - 1 gaps between the digits, checked one at a time.
        // One bit per gap, so this handles up to 63 digits. The time runs out long before that.
        for (long long cuts = 0; cuts < (1LL << (n - 1)); cuts++) {
            vector<string> pieces;
            int start = 0;
            for (int gap = 0; gap < n - 1; gap++) {
                if (cuts >> gap & 1) {
                    pieces.push_back(num.substr(start, gap + 1 - start));
                    start = gap + 1;
                }
            }
            pieces.push_back(num.substr(start));
            vector<long long> values;
            for (const string& piece : pieces) {
                bool leadingZero = piece.size() > 1 && piece[0] == '0';
                // More than 10 digits is always 2^31 or more.
                if (leadingZero || piece.size() > 10 || stoll(piece) >= LIMIT) break;
                values.push_back(stoll(piece));
            }
            if (values.size() < pieces.size()) continue;
            bool isChain = values.size() >= 3;
            for (int i = 2; i < (int)values.size(); i++) {
                long long x = values[i - 2], y = values[i - 1];
                long long nxt = x + y;
                if (values[i] != nxt) {
                    isChain = false;
                    break;
                }
            }
            if (isChain) return vector<int>(values.begin(), values.end());
        }
        return {};
    }
};

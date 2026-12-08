#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> splitIntoFibonacci(string num) {
        const long long LIMIT = 2147483648LL;  // 2^31
        int n = num.size();
        // A number below 2^31 has at most 10 digits, so longer pieces are never tried.
        for (int firstLen = 1; firstLen <= n && firstLen <= 10; firstLen++) {
            if (firstLen > 1 && num[0] == '0') break;
            long long first = stoll(num.substr(0, firstLen));
            if (first >= LIMIT) break;
            for (int secondLen = 1; firstLen + secondLen <= n && secondLen <= 10; secondLen++) {
                if (secondLen > 1 && num[firstLen] == '0') break;
                long long second = stoll(num.substr(firstLen, secondLen));
                if (second >= LIMIT) break;
                vector<long long> seq = {first, second};
                int pos = firstLen + secondLen;
                // The first two numbers force the rest of the chain. Keep going while the string agrees.
                while (pos < n) {
                    long long nxt = seq[seq.size() - 1] + seq[seq.size() - 2];
                    if (nxt >= LIMIT) break;
                    string text = to_string(nxt);
                    if (num.substr(pos, text.size()) != text) break;
                    seq.push_back(nxt);
                    pos += text.size();
                }
                if (pos == n && seq.size() >= 3) {
                    return vector<int>(seq.begin(), seq.end());
                }
            }
        }
        return {};
    }
};

#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string findCity(vector<vector<string>>& ranges, string ip) {
        long long target = toNumber(ip);
        for (auto& range : ranges) {
            long long startNumber = toNumber(range[0]), endNumber = toNumber(range[1]);
            if (startNumber <= target && target <= endNumber) {
                return range[2];
            }
        }
        return "";
    }

private:
    long long toNumber(const string& address) {
        vector<long long> parts(1, 0);
        for (char c : address) {
            if (c == '.') {
                parts.push_back(0);
            } else {
                parts.back() = parts.back() * 10 + (c - '0');
            }
        }
        long long value = 0;
        for (long long part : parts) {
            value = value * 256 + part;
        }
        return value;
    }
};

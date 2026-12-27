#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> ipToCidr(string start, long long n) {
        long long cur = 0;
        stringstream parts(start);
        string part;
        while (getline(parts, part, '.')) cur = cur * 256 + stoll(part);
        vector<string> out;
        while (n > 0) {
            long long aligned = cur ? (cur & -cur) : (1LL << 32);
            long long size = aligned;
            while (size > n) size /= 2;
            int k = 0;
            while ((1LL << (k + 1)) <= size) k++;
            out.push_back(to_string(cur >> 24) + "." + to_string((cur >> 16) & 255) + "." + to_string((cur >> 8) & 255) + "." + to_string(cur & 255) + "/" + to_string(32 - k));
            cur += size;
            n -= size;
        }
        return out;
    }
};

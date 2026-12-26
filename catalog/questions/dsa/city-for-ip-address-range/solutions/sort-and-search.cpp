#include <algorithm>
#include <string>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    string findCity(vector<vector<string>>& ranges, string ip) {
        vector<tuple<long long, long long, int>> rows;
        for (int i = 0; i < (int)ranges.size(); i++) {
            rows.emplace_back(toNumber(ranges[i][0]), toNumber(ranges[i][1]), i);
        }
        sort(rows.begin(), rows.end());
        long long target = toNumber(ip);
        // Find the last range that starts at or before the target.
        int low = 0, high = (int)rows.size() - 1, found = -1;
        while (low <= high) {
            int mid = low + (high - low) / 2;
            if (get<0>(rows[mid]) <= target) {
                found = mid;
                low = mid + 1;
            } else {
                high = mid - 1;
            }
        }
        if (found >= 0 && target <= get<1>(rows[found])) {
            return ranges[get<2>(rows[found])][2];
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

#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    // Keeps empty parts, so a trailing separator still counts as a part.
    vector<string> split(const string& text, char separator) {
        vector<string> pieces(1);
        for (char c : text) {
            if (c == separator) {
                pieces.push_back("");
            } else {
                pieces.back() += c;
            }
        }
        return pieces;
    }

public:
    string validIPAddress(string queryIP) {
        vector<string> parts = split(queryIP, '.');
        if (parts.size() == 4) {
            bool valid = true;
            for (const string& part : parts) {
                bool isNumber = part.size() >= 1 && part.size() <= 3 &&
                                all_of(part.begin(), part.end(), [](char c) { return c >= '0' && c <= '9'; });
                bool noExtraZero = part == "0" || part.empty() || part[0] != '0';
                bool inRange = isNumber && stoi(part) <= 255;
                if (!(isNumber && noExtraZero && inRange)) {
                    valid = false;
                    break;
                }
            }
            if (valid) return "IPv4";
        }

        const string hexDigits = "0123456789abcdefABCDEF";
        vector<string> groups = split(queryIP, ':');
        if (groups.size() == 8) {
            bool valid = true;
            for (const string& group : groups) {
                bool lengthOk = group.size() >= 1 && group.size() <= 4;
                bool allHex = all_of(group.begin(), group.end(),
                                     [&](char c) { return hexDigits.find(c) != string::npos; });
                if (!(lengthOk && allHex)) {
                    valid = false;
                    break;
                }
            }
            if (valid) return "IPv6";
        }
        return "Neither";
    }
};

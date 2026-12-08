#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string validIPAddress(string queryIP) {
        auto split = [](const string& s, char sep) {
            vector<string> parts;
            string current;
            for (char c : s) {
                if (c == sep) {
                    parts.push_back(current);
                    current.clear();
                } else {
                    current += c;
                }
            }
            parts.push_back(current);
            return parts;
        };
        auto isDigit = [](char c) { return c >= '0' && c <= '9'; };
        auto isHex = [&](char c) {
            return isDigit(c) || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
        };

        vector<string> ipv4Parts = split(queryIP, '.');
        if (ipv4Parts.size() == 4) {
            bool ok = true;
            for (const string& part : ipv4Parts) {
                if (part.empty() || part.size() > 3) { ok = false; break; }
                for (char c : part) {
                    if (!isDigit(c)) ok = false;
                }
                if (!ok) break;
                // A part with a leading zero is only allowed when it is exactly "0".
                if (part.size() > 1 && part[0] == '0') { ok = false; break; }
                if (stoi(part) > 255) { ok = false; break; }
            }
            if (ok) return "IPv4";
        }

        vector<string> ipv6Groups = split(queryIP, ':');
        if (ipv6Groups.size() == 8) {
            bool ok = true;
            for (const string& group : ipv6Groups) {
                if (group.empty() || group.size() > 4) { ok = false; break; }
                for (char c : group) {
                    if (!isHex(c)) ok = false;
                }
                if (!ok) break;
            }
            if (ok) return "IPv6";
        }
        return "Neither";
    }
};

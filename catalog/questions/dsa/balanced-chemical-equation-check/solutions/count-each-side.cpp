#include <cctype>
#include <map>
#include <string>
using namespace std;

map<string, long long> sideCounts(const string& side) {
    map<string, long long> counts;
    size_t start = 0;
    while (true) {
        size_t plus = side.find('+', start);
        string molecule = side.substr(start, plus == string::npos ? string::npos : plus - start);
        size_t i = 0;
        long long coefficient = 0;
        while (i < molecule.size() && isdigit((unsigned char)molecule[i])) {
            coefficient = coefficient * 10 + (molecule[i] - '0');
            i++;
        }
        if (coefficient == 0) coefficient = 1;
        while (i < molecule.size()) {
            string element(1, molecule[i++]);
            while (i < molecule.size() && islower((unsigned char)molecule[i])) element += molecule[i++];
            long long count = 0;
            while (i < molecule.size() && isdigit((unsigned char)molecule[i])) {
                count = count * 10 + (molecule[i] - '0');
                i++;
            }
            if (count == 0) count = 1;
            counts[element] += coefficient * count;
        }
        if (plus == string::npos) break;
        start = plus + 1;
    }
    return counts;
}

class Solution {
public:
    bool isBalanced(string equation) {
        string compact;
        for (char c : equation) if (c != ' ') compact += c;
        size_t eq = compact.find('=');
        return sideCounts(compact.substr(0, eq)) == sideCounts(compact.substr(eq + 1));
    }
};

#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    int countOccurrences(string parent, string sub) {
        for (auto &c : parent) c = tolower(c);
        for (auto &c : sub) c = tolower(c);
        int count = 0;
        size_t m = sub.size();
        for (size_t i = 0; i + m <= parent.size(); i++) {
            if (parent.compare(i, m, sub) == 0) count++;
        }
        return count;
    }
};

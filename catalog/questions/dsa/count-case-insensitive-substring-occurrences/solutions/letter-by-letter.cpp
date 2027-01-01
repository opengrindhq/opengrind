#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    int countOccurrences(const string& parent, const string& sub) {
        int m = sub.size();
        int last = (int)parent.size() - m; // the last start that leaves room for sub
        int count = 0;
        for (int start = 0; start <= last; start++) {
            int k = 0;
            while (k < m && tolower(parent[start + k]) == tolower(sub[k])) k++;
            if (k == m) count++;
        }
        return count;
    }
};

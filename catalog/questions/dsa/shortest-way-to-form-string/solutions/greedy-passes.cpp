#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int shortestWay(string source, string target) {
        unordered_set<char> inSource(source.begin(), source.end());
        for (char c : target) {
            if (!inSource.count(c)) return -1;
        }
        int passes = 0;
        size_t start = 0;  // where the next piece begins in target
        while (start < target.size()) {
            passes++;
            size_t end = start;
            for (char ch : source) {
                if (end < target.size() && ch == target[end]) end++;
            }
            start = end;
        }
        return passes;
    }
};

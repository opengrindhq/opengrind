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
        size_t j = 0;
        while (j < target.size()) {
            passes++;
            for (size_t i = 0; i < source.size() && j < target.size(); i++) {
                if (source[i] == target[j]) j++;
            }
        }
        return passes;
    }
};

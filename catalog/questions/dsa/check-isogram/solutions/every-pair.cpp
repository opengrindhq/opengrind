#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    bool isIsogram(string text) {
        string lower = text;
        for (char& c : lower) c = (char)tolower((unsigned char)c);
        int n = (int)lower.size();
        for (int i = 0; i < n; i++) {
            if (lower[i] < 'a' || lower[i] > 'z') continue;
            for (int j = i + 1; j < n; j++) {
                if (lower[i] == lower[j]) return false;
            }
        }
        return true;
    }
};

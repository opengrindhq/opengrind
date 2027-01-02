#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> countLetters(string& s) {
        string message;
        size_t i = 0, n = s.size();
        while (i < n) {
            int letter;
            if (i + 2 < n && s[i + 2] == '#') {
                letter = (s[i] - '0') * 10 + (s[i + 1] - '0');
                i += 3;
            } else {
                letter = s[i] - '0';
                i += 1;
            }
            long long times = 1;
            if (i < n && s[i] == '[') {
                size_t end = s.find(']', i);
                times = stoll(s.substr(i + 1, end - i - 1));
                i = end + 1;
            }
            char name = 'A' + letter - 1;
            message.append(times, name);
        }
        vector<long long> freq(26, 0);
        for (char name : message) freq[name - 'A']++;
        return freq;
    }
};

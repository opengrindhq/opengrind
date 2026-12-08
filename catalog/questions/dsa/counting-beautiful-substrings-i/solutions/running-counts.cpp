#include <string>
using namespace std;

class Solution {
public:
    int beautifulSubstrings(string s, int k) {
        int n = s.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int vowels = 0, consonants = 0;
            for (int end = start; end < n; end++) {
                char c = s[end];
                if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u') {
                    vowels++;
                } else {
                    consonants++;
                }
                if (vowels == consonants && vowels * consonants % k == 0) {
                    total++;
                }
            }
        }
        return total;
    }
};

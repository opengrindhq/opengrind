#include <string>
using namespace std;

class Solution {
public:
    int beautifulSubstrings(string s, int k) {
        int n = s.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                int vowels = 0, consonants = 0;
                for (int i = start; i <= end; i++) {
                    char letter = s[i];
                    if (letter == 'a' || letter == 'e' || letter == 'i' || letter == 'o' || letter == 'u') {
                        vowels++;
                    } else {
                        consonants++;
                    }
                }
                if (vowels == consonants) {
                    int product = vowels * consonants;
                    if (product % k == 0) {
                        total++;
                    }
                }
            }
        }
        return total;
    }
};

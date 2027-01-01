#include <string>
using namespace std;

class Solution {
public:
    long long beautifulSubstrings(string s, int k) {
        int n = s.size();
        long long count = 0;
        for (int start = 0; start < n; start++) {
            long long vowels = 0, consonants = 0;
            for (int end = start; end < n; end++) {
                if (string("aeiou").find(s[end]) != string::npos) {
                    vowels++;
                } else {
                    consonants++;
                }
                long long product = vowels * consonants;
                if (vowels == consonants && product % k == 0) count++;
            }
        }
        return count;
    }
};

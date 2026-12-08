#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    long long beautifulSubstrings(string s, int k) {
        // The smallest r with r * r a multiple of k: a vowel count is a multiple of k's root exactly when its square is.
        long long root = 1;
        while (root * root % k != 0) root++;
        long long n = s.size();
        unordered_map<long long, long long> seen;
        seen[n * root] = 1;
        long long vowels = 0, balance = 0, total = 0;
        for (char ch : s) {
            if (string("aeiou").find(ch) != string::npos) {
                vowels++;
                balance++;
            } else {
                balance--;
            }
            long long key = (balance + n) * root + vowels % root;
            total += seen[key];
            seen[key]++;
        }
        return total;
    }
};

#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    long long beautifulSubstrings(string s, int k) {
        // The smallest number whose square is a multiple of k. v * v is a multiple of k exactly when v is a multiple of it.
        long long root = 1;
        while (root * root % k != 0) root++;
        long long n = s.size();
        // One number holds the balance and the remainder. Adding n keeps the balance from going below zero.
        unordered_map<long long, long long> seen;
        seen[n * root] = 1;
        long long vowels = 0, balance = 0, count = 0;
        for (char ch : s) {
            if (string("aeiou").find(ch) != string::npos) {
                vowels++;
                balance++;
            } else {
                balance--;
            }
            long long remainder = vowels % root;
            long long key = (balance + n) * root + remainder;
            long long found = seen[key];
            count += found;
            seen[key] = found + 1;
        }
        return count;
    }
};

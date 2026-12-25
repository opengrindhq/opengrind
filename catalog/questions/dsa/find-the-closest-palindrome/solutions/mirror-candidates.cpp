#include <string>
#include <vector>
using namespace std;

class Solution {
    static long long pow10Of(int k) {
        long long p = 1;
        for (int i = 0; i < k; i++) p *= 10;
        return p;
    }

public:
    string nearestPalindromic(string n) {
        int length = (int)n.size();
        long long x = stoll(n);
        int half = (length + 1) / 2;
        // The largest number with one digit fewer, and the smallest palindrome with one digit more.
        long long shorter = pow10Of(length - 1) - 1;
        long long longer = pow10Of(length) + 1;
        vector<string> candidates = {to_string(shorter), to_string(longer)};
        long long prefix = stoll(n.substr(0, half));
        for (long long left = prefix - 1; left <= prefix + 1; left++) {
            string front = to_string(left);
            if ((int)front.size() != half) continue;
            // On an odd length the middle digit is not copied.
            string back = front.substr(0, length / 2);
            back = string(back.rbegin(), back.rend());
            string mirror = front + back;
            candidates.push_back(mirror);
        }
        long long nearest = shorter;
        for (const string& text : candidates) {
            long long candidate = stoll(text);
            long long gap = candidate > x ? candidate - x : x - candidate;
            long long bestGap = nearest > x ? nearest - x : x - nearest;
            if (gap == 0) continue;
            if (gap < bestGap || (gap == bestGap && candidate < nearest)) nearest = candidate;
        }
        return to_string(nearest);
    }
};

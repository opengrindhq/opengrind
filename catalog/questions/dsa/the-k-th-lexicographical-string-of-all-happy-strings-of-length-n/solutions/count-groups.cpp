#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string getHappyString(int n, int k) {
        // Each first letter starts a group of 2^(n-1) valid strings.
        int total = 3 * (1 << (n - 1));
        if (k > total) return "";
        int idx = k - 1;
        int block = 1 << (n - 1);
        char first = "abc"[idx / block];
        idx %= block;
        string result(1, first);
        char prev = first;
        for (int remaining = n - 2; remaining >= 0; remaining--) {
            // After the first letter, each position has two allowed letters, and 2^remaining strings under each.
            int size = 1 << remaining;
            vector<char> choices;
            for (char c : string("abc")) {
                if (c != prev) choices.push_back(c);
            }
            char next = choices[idx / size];
            idx %= size;
            result += next;
            prev = next;
        }
        return result;
    }
};

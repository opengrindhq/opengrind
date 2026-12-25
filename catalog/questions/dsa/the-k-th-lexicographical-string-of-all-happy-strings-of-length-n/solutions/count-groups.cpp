#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string getHappyString(int n, int k) {
        // Three choices for the first letter, then two at each later place.
        int total = 3 * (1 << (n - 1));
        if (k > total) return "";
        int skip = k - 1;  // strings that come before the answer
        string result;
        char prev = ' ';
        for (int remaining = n - 1; remaining >= 0; remaining--) {
            int size = 1 << remaining;  // strings under each letter allowed here
            vector<char> choices;  // all three at the first place, two after it
            for (char c : string("abc")) {
                if (c != prev) choices.push_back(c);
            }
            int group = skip / size;  // whole blocks to pass
            skip %= size;  // what is left to skip inside the next block
            prev = choices[group];
            result += prev;
        }
        return result;
    }
};

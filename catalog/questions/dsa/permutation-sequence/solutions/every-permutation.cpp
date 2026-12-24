#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string getPermutation(int n, int k) {
        vector<bool> used(n + 1, false);
        string text;
        build(n, text, used);
        return everything[k - 1];
    }

private:
    vector<string> everything;

    void build(int n, string& text, vector<bool>& used) {
        if ((int)text.size() == n) {
            everything.push_back(text);
            return;
        }
        // Smallest unused digit first, so the list comes out in order.
        for (int digit = 1; digit <= n; digit++) {
            if (used[digit]) continue;
            used[digit] = true;
            text += to_string(digit);
            build(n, text, used);
            text.pop_back();
            used[digit] = false;
        }
    }
};

#include <deque>
#include <queue>
#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    string rearrangeString(string s, int k) {
        if (k <= 1) return s;
        int left[26] = {0};  // copies of each letter still to place
        for (char ch : s) left[ch - 'a']++;
        // The heap holds the letters that may go next, as (copies left, letter), most copies left first.
        priority_queue<pair<int, char>> heap;
        for (int c = 0; c < 26; c++) {
            if (left[c] > 0) heap.push(make_pair(left[c], (char)('a' + c)));
        }
        deque<char> cooling;  // the letters placed last, waiting until k - 1 others have gone in after them
        string out;
        while (!heap.empty()) {
            char ch = heap.top().second;
            heap.pop();
            out += ch;
            left[ch - 'a']--;
            cooling.push_back(ch);
            if ((int)cooling.size() == k) {
                char back = cooling.front();  // its wait is over
                cooling.pop_front();
                if (left[back - 'a'] > 0) heap.push(make_pair(left[back - 'a'], back));
            }
        }
        return out.size() == s.size() ? out : "";
    }
};

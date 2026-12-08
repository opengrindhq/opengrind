#include <deque>
#include <queue>
#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    string rearrangeString(string s, int k) {
        if (k <= 1) return s;
        int count[26] = {0};
        for (char ch : s) count[ch - 'a']++;
        // Pairs of (copies left, letter), largest first. The top is the letter with the most copies.
        priority_queue<pair<int, char>> heap;
        for (int c = 0; c < 26; c++) {
            if (count[c] > 0) heap.push(make_pair(count[c], (char)('a' + c)));
        }
        // Letters just placed, each with the copies it has left, waiting until k - 1 others go in.
        deque<pair<int, char>> cooling;
        string out;
        while (!heap.empty()) {
            pair<int, char> top = heap.top();
            heap.pop();
            out += top.second;
            cooling.push_back(make_pair(top.first - 1, top.second));
            if ((int)cooling.size() == k) {
                pair<int, char> released = cooling.front();
                cooling.pop_front();
                if (released.first > 0) heap.push(released);
            }
        }
        return (int)out.size() == (int)s.size() ? out : "";
    }
};

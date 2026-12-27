#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int getMaxRepetitions(string s1, int n1, string s2, int n2) {
        int len2 = s2.size();
        // A place is the index in s2 of the letter needed next. For each place a copy of s1 can start at:
        // the place it ends at, and how many whole s2 it finishes.
        vector<int> nextPos(len2, 0), completed(len2, 0);
        for (int start = 0; start < len2; start++) {
            int pos = start, count = 0;
            for (char ch : s1) {
                char needed = s2[pos];
                if (ch == needed) {
                    pos++;
                    if (pos == len2) {
                        pos = 0;
                        count++;
                    }
                }
            }
            nextPos[start] = pos;
            completed[start] = count;
        }
        long long total = 0;
        int place = 0;
        for (int copy = 1; copy <= n1; copy++) {
            int gained = completed[place];
            total += gained;
            place = nextPos[place];
        }
        return (int)(total / n2);
    }
};

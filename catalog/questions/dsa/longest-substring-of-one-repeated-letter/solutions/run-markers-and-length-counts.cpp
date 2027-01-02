#include <algorithm>
#include <queue>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> longestRepeating(string s, string queryCharacters, vector<int>& queryIndices) {
        int n = s.size();
        const int BLOCK = 256;
        vector<char> chars(s.begin(), s.end());
        // starts[j] is 1 when a run starts at j; starts[n] is an end marker. blockHasStart[b] is 1 when block b holds a marker.
        vector<unsigned char> starts(n + 1, 0), blockHasStart(n / BLOCK + 1, 0);
        starts[0] = 1;
        starts[n] = 1;
        for (int j = 1; j < n; j++)
            if (chars[j] != chars[j - 1]) starts[j] = 1;
        int blocks = n / BLOCK + 1;
        for (int b = 0; b < blocks; b++)
            for (int j = b * BLOCK; j < min((b + 1) * BLOCK, n + 1); j++)
                if (starts[j]) {
                    blockHasStart[b] = 1;
                    break;
                }
        // count[length] is how many runs have that length.
        vector<int> count(n + 2, 0);
        int start = 0;
        for (int j = 1; j <= n; j++)
            if (starts[j]) {
                count[j - start]++;
                start = j;
            }
        priority_queue<int> heap;
        for (int length = 1; length <= n; length++)
            if (count[length] > 0) heap.push(length);

        auto runStart = [&](int i) {
            int b = i / BLOCK;
            for (int j = i; j >= b * BLOCK; j--)
                if (starts[j]) return j;
            for (int other = b - 1; other >= 0; other--)
                if (blockHasStart[other]) {
                    for (int j = min((other + 1) * BLOCK, n + 1) - 1; j >= other * BLOCK; j--)
                        if (starts[j]) return j;
                }
            return 0;
        };

        auto runEnd = [&](int i) {
            int j = i + 1;
            int b = j / BLOCK;
            int end = min((b + 1) * BLOCK, n + 1);
            for (int t = j; t < end; t++)
                if (starts[t]) return t;
            for (int other = b + 1; other < blocks; other++)
                if (blockHasStart[other]) {
                    int e = min((other + 1) * BLOCK, n + 1);
                    for (int t = other * BLOCK; t < e; t++)
                        if (starts[t]) return t;
                }
            return n;
        };

        auto setMarker = [&](int j, unsigned char v) {
            starts[j] = v;
            int other = j / BLOCK;
            blockHasStart[other] = 0;
            for (int t = other * BLOCK; t < min((other + 1) * BLOCK, n + 1); t++)
                if (starts[t]) {
                    blockHasStart[other] = 1;
                    break;
                }
        };

        auto runsTouching = [&](int lo, int hi) {
            vector<pair<int, int>> runs;
            int start = runStart(lo);
            while (start <= hi) {
                int end = runEnd(start);
                runs.push_back({start, end});
                if (end >= n) break;
                start = end;
            }
            return runs;
        };

        vector<int> answers;
        for (size_t q = 0; q < queryIndices.size(); q++) {
            int i = queryIndices[q];
            char ch = queryCharacters[q];
            if (chars[i] != ch) {
                int lo = i > 0 ? i - 1 : 0;
                int hi = i + 1 < n ? i + 1 : n - 1;
                vector<pair<int, int>> oldRuns = runsTouching(lo, hi);
                for (auto& run : oldRuns) count[run.second - run.first]--;
                chars[i] = ch;
                if (i >= 1) setMarker(i, chars[i] != chars[i - 1]);
                if (i + 1 <= n - 1) setMarker(i + 1, chars[i + 1] != chars[i]);
                vector<pair<int, int>> newRuns = runsTouching(lo, hi);
                for (auto& run : newRuns) {
                    int length = run.second - run.first;
                    if (count[length] == 0) heap.push(length);
                    count[length]++;
                }
            }
            // A length whose count fell to 0 stays in the heap until it reaches the top.
            while (count[heap.top()] == 0) heap.pop();
            int longest = heap.top();
            answers.push_back(longest);
        }
        return answers;
    }
};

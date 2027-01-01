#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> numberOfAlternatingGroups(vector<int>& colors, vector<vector<int>>& queries) {
        int n = colors.size();
        vector<int> col = colors;
        vector<int> cut(n);
        for (int p = 0; p < n; p++) cut[p] = col[p] == col[(p + 1) % n];
        vector<int> cutTree(n + 1, 0);
        vector<int> stretchTree(n + 1, 0);
        vector<int> tileTree(n + 1, 0);
        int top = 1;
        while (top * 2 <= n) top *= 2;
        int m = 0;

        auto cutAdd = [&](int p, int d) {
            for (int i = p + 1; i <= n; i += i & -i) cutTree[i] += d;
        };
        auto cutPrefix = [&](int p) {
            int s = 0;
            for (int i = p; i > 0; i -= i & -i) s += cutTree[i];
            return s;
        };
        auto cutKth = [&](int k) {
            int pos = 0;
            for (int bit = top; bit > 0; bit >>= 1) {
                if (pos + bit <= n && cutTree[pos + bit] < k) {
                    pos += bit;
                    k -= cutTree[pos];
                }
            }
            return pos;
        };
        auto arcAdd = [&](int length, int sign) {
            int tiles = sign * length;
            for (int i = length; i <= n; i += i & -i) {
                stretchTree[i] += sign;
                tileTree[i] += tiles;
            }
        };
        auto arcPrefix = [&](int length) {
            int stretches = 0, tiles = 0;
            for (int i = length; i > 0; i -= i & -i) {
                stretches += stretchTree[i];
                tiles += tileTree[i];
            }
            return pair<int, int>(stretches, tiles);
        };
        auto dist = [&](int a, int b) {
            int d = ((b - a) % n + n) % n;
            return d ? d : n;
        };
        auto insertCut = [&](int p) {
            if (m == 0) {
                arcAdd(n, 1);
            } else {
                int k = cutPrefix(p);
                int a = k > 0 ? cutKth(k) : cutKth(m);
                int k2 = cutPrefix(p + 1);
                int b = k2 < m ? cutKth(k2 + 1) : cutKth(1);
                arcAdd(dist(a, b), -1);
                arcAdd(dist(a, p), 1);
                arcAdd(dist(p, b), 1);
            }
            cutAdd(p, 1);
            m++;
        };
        auto removeCut = [&](int p) {
            cutAdd(p, -1);
            m--;
            if (m == 0) {
                arcAdd(n, -1);
                return;
            }
            int k = cutPrefix(p);
            int a = k > 0 ? cutKth(k) : cutKth(m);
            int k2 = cutPrefix(p + 1);
            int b = k2 < m ? cutKth(k2 + 1) : cutKth(1);
            arcAdd(dist(a, p), -1);
            arcAdd(dist(p, b), -1);
            arcAdd(dist(a, b), 1);
        };

        for (int p = 0; p < n; p++) {
            if (cut[p]) insertCut(p);
        }

        vector<int> answers;
        for (auto& q : queries) {
            if (q[0] == 1) {
                int size = q[1];
                if (m == 0) {
                    answers.push_back(n);
                } else {
                    int tail = size - 1;
                    pair<int, int> shorter = arcPrefix(tail);
                    int stretchesShort = shorter.first, tilesShort = shorter.second;
                    int stretchesLong = m - stretchesShort;
                    int tilesLong = n - tilesShort;
                    int count = tilesLong - tail * stretchesLong;
                    answers.push_back(count);
                }
            } else {
                int idx = q[1], color = q[2];
                if (col[idx] != color) {
                    col[idx] = color;
                    int touched[2] = {(idx - 1 + n) % n, idx};
                    for (int p : touched) {
                        int now = col[p] == col[(p + 1) % n];
                        if (now != cut[p]) {
                            cut[p] = now;
                            if (now) {
                                insertCut(p);
                            } else {
                                removeCut(p);
                            }
                        }
                    }
                }
            }
        }
        return answers;
    }
};

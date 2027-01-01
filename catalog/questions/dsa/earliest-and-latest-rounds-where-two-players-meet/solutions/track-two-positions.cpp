#include <algorithm>
#include <map>
#include <set>
#include <tuple>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> earliestAndLatest(int n, int firstPlayer, int secondPlayer) {
        pair<int, int> answer = solve(n, firstPlayer, secondPlayer);
        return {answer.first, answer.second};
    }

private:
    map<tuple<int, int, int>, pair<int, int>> memo;

    static set<pair<int, int>> nextPlaces(int size, int first, int second) {
        set<pair<int, int>> places = {{1, 2}};  // where our two would stand if nobody else went on
        for (int i = 1; i <= (size + 1) / 2; i++) {
            int j = size + 1 - i;  // the opponent of i; the middle place is its own
            // Ours wins, and nobody else goes on.
            if (i == first || i == second || j == first || j == second) continue;
            set<pair<int, int>> pushed;
            for (const pair<int, int>& place : places)
                for (int p : {i, j}) {
                    // The winner p pushes back each of ours that stands behind it.
                    int dx = p < first ? 1 : 0, dy = p < second ? 1 : 0;
                    pushed.insert({place.first + dx, place.second + dy});
                }
            places = pushed;
        }
        return places;
    }

    // Rounds until our two meet, as (earliest, latest), from a row of this size.
    pair<int, int> solve(int size, int first, int second) {
        if (first + second == size + 1) return {1, 1};
        tuple<int, int, int> key = {size, first, second};
        auto known = memo.find(key);
        if (known != memo.end()) return known->second;
        int half = (size + 1) / 2;
        int early = size, late = 0;
        for (const pair<int, int>& place : nextPlaces(size, first, second)) {
            pair<int, int> sub = solve(half, place.first, place.second);
            early = min(early, sub.first);
            late = max(late, sub.second);
        }
        pair<int, int> result = {early + 1, late + 1};
        memo[key] = result;
        return result;
    }
};

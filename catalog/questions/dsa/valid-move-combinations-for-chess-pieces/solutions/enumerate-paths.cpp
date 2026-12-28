#include <algorithm>
#include <array>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    struct Choice {
        array<pair<int, int>, 8> path; // the square the piece stands on at seconds 0 to 7
        int steps;                     // how many seconds it travels before it stops
    };

    static vector<pair<int, int>> linesOf(const string& piece) {
        vector<pair<int, int>> lines;
        if (piece == "rook" || piece == "queen") {
            lines.insert(lines.end(), {{1, 0}, {-1, 0}, {0, 1}, {0, -1}});
        }
        if (piece == "bishop" || piece == "queen") {
            lines.insert(lines.end(), {{1, 1}, {1, -1}, {-1, 1}, {-1, -1}});
        }
        return lines;
    }

    static bool onBoard(int r, int c) {
        return 1 <= r && r <= 8 && 1 <= c && c <= 8;
    }

    // Stay put, or travel along one of the piece's lines to a square on the board.
    static vector<Choice> choicesFor(const string& piece, int r, int c) {
        vector<Choice> choices;
        Choice stay;
        stay.path.fill({r, c});
        stay.steps = 0;
        choices.push_back(stay);
        for (const auto& line : linesOf(piece)) {
            int dr = line.first, dc = line.second;
            // How many squares this line has before the edge of the board.
            int reach = 0;
            while (onBoard(r + dr * (reach + 1), c + dc * (reach + 1))) reach++;
            for (int steps = 1; steps <= reach; steps++) {
                Choice choice;
                for (int t = 0; t < 8; t++) {
                    int walked = min(t, steps);
                    choice.path[t] = {r + dr * walked, c + dc * walked};
                }
                choice.steps = steps;
                choices.push_back(choice);
            }
        }
        return choices;
    }

    // The first second at which two pieces share a square, or 0 if they never do.
    static int firstClash(const vector<const Choice*>& chosen) {
        // Nothing moves after the last arrival, so the check stops there.
        int lastArrival = 0;
        for (const Choice* choice : chosen) lastArrival = max(lastArrival, choice->steps);
        for (int t = 1; t <= lastArrival; t++) {
            for (size_t i = 0; i < chosen.size(); i++) {
                for (size_t j = i + 1; j < chosen.size(); j++) {
                    if (chosen[i]->path[t] == chosen[j]->path[t]) return t;
                }
            }
        }
        return 0;
    }

    // Pieces before i have their choice. Counts the ways to finish that never clash.
    static int countFrom(const vector<vector<Choice>>& options, vector<const Choice*>& chosen, size_t i) {
        if (i == options.size()) {
            return firstClash(chosen) == 0 ? 1 : 0;
        }
        int count = 0;
        for (const Choice& choice : options[i]) {
            chosen[i] = &choice;
            count += countFrom(options, chosen, i + 1);
        }
        return count;
    }

public:
    int countCombinations(vector<string>& pieces, vector<vector<int>>& positions) {
        vector<vector<Choice>> options;
        for (size_t i = 0; i < pieces.size(); i++) {
            options.push_back(choicesFor(pieces[i], positions[i][0], positions[i][1]));
        }
        vector<const Choice*> chosen(pieces.size());
        return countFrom(options, chosen, 0);
    }
};

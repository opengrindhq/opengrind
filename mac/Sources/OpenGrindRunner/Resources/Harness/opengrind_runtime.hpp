// OpenGrind test harness runtime for C++ solutions: the part every solution is compiled
// against. The non-template code lives in opengrind_runtime.cpp.
//
// The runner builds the solution as
//
//     clang++ <flags> -include opengrind_runtime.hpp main.cpp opengrind_runtime.cpp
//
// or, once it has cached them, with this header precompiled and opengrind_runtime.cpp as a
// ready object file. main.cpp is generated:
//
//     #include "solution.cpp"     // the candidate's code, so diagnostics keep its line numbers
//     <a few lines naming the class and methods to call>
//     int main(int argc, char** argv) { return opengrind::run_main(argc, argv, opengrind_case); }
//
// Argument and return types are deduced from the candidate's own member function
// pointers, so `vector<int>&`, `const vector<int>&` and `vector<long long>` all work.
//
// The kinds beyond lists, trees and linked lists (graphs, nested integers, provided APIs and
// globals ...) live in opengrind_kinds.hpp, each behind OPENGRIND_KIND_<NAME>: main.cpp defines
// the ones its signature uses before including it. Several are a class called `Node`, so this
// header (which is precompiled once for every solution) defines none of them; it holds what they
// share: the signature's view of each call, node references, and call limits.
//
// Protocol (shared by every language, see docs/mac/modules/runner.md):
//
//     ./solution spec.json results.jsonl START
//
// Results go to the results file as JSON lines. Everything the candidate prints during a
// test, through stdout or stderr, is captured at the file-descriptor level in
// case_out.txt, so results and output never mix.
#pragma once

// Before any standard header: it changes what a failed libc++ check does. It sits beside this
// file wherever this file is written.
#include "opengrind_hardening.hpp"

#include <algorithm>
#include <array>
#include <bitset>
#include <cassert>
#include <cctype>
#include <cerrno>
#include <chrono>
#include <climits>
#include <cmath>
#include <cstdint>
#include <cstdio>
#include <cstdlib>
#include <cstring>
#include <deque>
#include <functional>
#include <iomanip>
#include <iostream>
#include <iterator>
#include <limits>
#include <list>
#include <map>
#include <memory>
#include <numeric>
#include <optional>
#include <queue>
#include <random>
#include <set>
#include <sstream>
#include <stack>
#include <string>
#include <string_view>
#include <tuple>
#include <type_traits>
#include <typeinfo>
#include <unordered_map>
#include <unordered_set>
#include <utility>
#include <vector>

using namespace std;

struct ListNode {
    int val;
    ListNode *next;
    ListNode() : val(0), next(nullptr) {}
    ListNode(int x) : val(x), next(nullptr) {}
    ListNode(int x, ListNode *next) : val(x), next(next) {}
};

struct TreeNode {
    int val;
    TreeNode *left;
    TreeNode *right;
    TreeNode() : val(0), left(nullptr), right(nullptr) {}
    TreeNode(int x) : val(x), left(nullptr), right(nullptr) {}
    TreeNode(int x, TreeNode *left, TreeNode *right) : val(x), left(left), right(right) {}
};

namespace opengrind {

constexpr std::size_t kMaxNodes = 1000000;

// ------------------------------------------------------------------ JSON

class Json {
public:
    enum class Kind { Null, Bool, Int, Double, String, Array, Object };

    Kind kind = Kind::Null;
    bool boolean = false;
    long long integer = 0;
    double number = 0;
    std::string text;
    std::vector<Json> items;
    std::vector<std::pair<std::string, Json>> fields;

    static Json of_bool(bool b) { Json j; j.kind = Kind::Bool; j.boolean = b; return j; }
    static Json of_int(long long i) { Json j; j.kind = Kind::Int; j.integer = i; return j; }
    static Json of_double(double d) { Json j; j.kind = Kind::Double; j.number = d; return j; }
    static Json of_string(std::string s) { Json j; j.kind = Kind::String; j.text = std::move(s); return j; }
    static Json array() { Json j; j.kind = Kind::Array; return j; }
    static Json object() { Json j; j.kind = Kind::Object; return j; }

    std::size_t size() const { return items.size(); }

    const Json& operator[](std::size_t i) const {
        if (kind != Kind::Array || i >= items.size()) throw std::invalid_argument("test input is missing an argument");
        return items[i];
    }

    const Json* find(const std::string& key) const {
        for (const auto& field : fields)
            if (field.first == key) return &field.second;
        return nullptr;
    }

    Json& set(const std::string& key, Json value) {
        fields.emplace_back(key, std::move(value));
        return *this;
    }
};

Json parse(const std::string& text);
void write(std::string& out, const Json& value);
// Short JSON text for error messages.
std::string brief(const Json& value);

struct CaseFailure {
    std::string message;
    std::string kind;
    std::optional<Json> partial;
};

// Throws an "internal" CaseFailure: the test data doesn't match the signature.
[[noreturn]] void bad_test_data(const std::string& what);

// ------------------------------------------------------------------ the arguments' nodes
//
// Converters of node structures tell the runtime which nodes they built, so that a test value can
// name a node of an earlier argument ("root[3]", a list's "tailTo"), a returned node can be found
// among the arguments' (returnsNode), and a returned copy can be checked to share none (returnsCopy).

// The parameter ({"name", "type", "maxCalls"...}) whose argument `value` is, or null for a value
// nested inside an argument.
const Json* parameter_of(const Json& value);
// The `maxCalls` of the parameter whose argument `value` is, or -1.
long long max_calls(const Json& value);
// Records the nodes built from `value` by position: an index in the value as the test writes it
// (level order for trees, record index for records), nullptr for an empty slot.
void built(const Json& value, const std::type_info& type, std::vector<void*> nodes);
// The node a reference like "root[3]" names; an internal failure if there is none.
void* node_ref(const Json& ref, const std::type_info& type);
template <class N>
N* node_at(const Json& ref) { return static_cast<N*>(node_ref(ref, typeid(N))); }
// A record's position of another node, checked against the number of records.
std::size_t record_position(const Json& position, std::size_t count);

// While a returned value is encoded for a function that must return new nodes: the nodes built
// for the test's arguments. Null otherwise.
const std::unordered_set<const void*>* input_nodes();
[[noreturn]] void returned_input_node();

// Every node of a value being encoded goes through check().
struct NewNodes {
    const std::unordered_set<const void*>* inputs = input_nodes();
    void check(const void* node) const { if (inputs && inputs->count(node)) returned_input_node(); }
};

// A provided API or global used wrongly (too many calls, an index out of range): fails the test,
// even if the candidate's code catches the exception.
[[noreturn]] void api_failure(const std::string& message);

// ------------------------------------------------------------------ conversions

template <class>
inline constexpr bool unsupported_type = false;

// Each supported C++ type has `static T from(const Json&)` and `static Json to(const T&)`.
template <class T, class Enable = void>
struct Conv {
    static_assert(unsupported_type<T>,
                  "OpenGrind: a parameter or return type of your method is not supported by the test harness");
};

template <class T>
struct Conv<T, std::enable_if_t<std::is_integral_v<T> && !std::is_same_v<T, bool> && !std::is_same_v<T, char>>> {
    static T from(const Json& j) {
        long long v;
        if (j.kind == Json::Kind::Int) v = j.integer;
        else if (j.kind == Json::Kind::Double && j.number == std::floor(j.number)) v = static_cast<long long>(j.number);
        else throw std::invalid_argument("expected an integer, got " + brief(j));
        if constexpr (std::is_signed_v<T>) {
            if (v < static_cast<long long>(std::numeric_limits<T>::min()) || v > static_cast<long long>(std::numeric_limits<T>::max()))
                throw std::invalid_argument(std::to_string(v) + " does not fit in the declared integer type");
        } else {
            if (v < 0 || static_cast<unsigned long long>(v) > static_cast<unsigned long long>(std::numeric_limits<T>::max()))
                throw std::invalid_argument(std::to_string(v) + " does not fit in the declared unsigned type");
        }
        return static_cast<T>(v);
    }
    static Json to(const T& v) {
        if constexpr (std::is_unsigned_v<T>) {
            if (static_cast<unsigned long long>(v) > static_cast<unsigned long long>(LLONG_MAX)) return Json::of_double(static_cast<double>(v));
        }
        return Json::of_int(static_cast<long long>(v));
    }
};

template <class T>
struct Conv<T, std::enable_if_t<std::is_floating_point_v<T>>> {
    static T from(const Json& j) {
        if (j.kind == Json::Kind::Int) return static_cast<T>(j.integer);
        if (j.kind == Json::Kind::Double) return static_cast<T>(j.number);
        throw std::invalid_argument("expected a number, got " + brief(j));
    }
    static Json to(const T& v) { return Json::of_double(static_cast<double>(v)); }
};

template <>
struct Conv<bool> {
    static bool from(const Json& j) {
        if (j.kind != Json::Kind::Bool) throw std::invalid_argument("expected true or false, got " + brief(j));
        return j.boolean;
    }
    static Json to(bool v) { return Json::of_bool(v); }
};

template <>
struct Conv<char> {
    static char from(const Json& j) {
        if (j.kind != Json::Kind::String || j.text.size() != 1) throw std::invalid_argument("expected a one-character string, got " + brief(j));
        return j.text[0];
    }
    static Json to(char v) { return Json::of_string(std::string(1, v)); }
};

template <>
struct Conv<std::string> {
    static std::string from(const Json& j) {
        if (j.kind != Json::Kind::String) throw std::invalid_argument("expected a string, got " + brief(j));
        return j.text;
    }
    static Json to(const std::string& v) { return Json::of_string(v); }
};

template <class T>
struct Conv<std::vector<T>> {
    static std::vector<T> from(const Json& j) {
        if (j.kind != Json::Kind::Array) throw std::invalid_argument("expected an array, got " + brief(j));
        std::vector<T> out;
        out.reserve(j.items.size());
        for (const auto& item : j.items) out.push_back(Conv<T>::from(item));
        return out;
    }
    static Json to(const std::vector<T>& v) {
        Json out = Json::array();
        out.items.reserve(v.size());
        for (const auto& item : v) out.items.push_back(Conv<T>::to(item));
        return out;
    }
};

template <>
struct Conv<ListNode*> {
    static ListNode* from(const Json& j);
    static Json to(const ListNode* node);
};

template <>
struct Conv<TreeNode*> {
    static TreeNode* from(const Json& j);
    static Json to(const TreeNode* root);
};

// ------------------------------------------------------------------ parameters that aren't passed

// Builds the argument of a parameter the function doesn't take (the list a given node belongs to,
// the bad version behind isBadVersion) from its test value and its parameter; returns what the
// argument's value is after the call, for when it is the answer (inPlaceArgument).
using HiddenBuilder = std::function<std::function<Json()>(const Json& value, const Json& param)>;

// Registers the builder for a type name of the signature. opengrind_kinds.hpp registers its kinds'
// at static initialisation; ListNode and TreeNode are built in.
bool register_hidden(const std::string& type, HiddenBuilder build);

template <class T>
HiddenBuilder hidden_value() {
    return [](const Json& value, const Json&) -> std::function<Json()> {
        T built = Conv<T>::from(value);
        return [built] { return Conv<T>::to(built); };
    };
}

// ------------------------------------------------------------------ calling the candidate

template <class T>
using Bare = std::remove_cv_t<std::remove_reference_t<T>>;

// Milliseconds spent inside the candidate's code during the current test.
double& call_ms();

template <class F>
decltype(auto) timed(F&& f) {
    struct Timer {
        std::chrono::steady_clock::time_point started = std::chrono::steady_clock::now();
        ~Timer() { call_ms() += std::chrono::duration<double, std::milli>(std::chrono::steady_clock::now() - started).count(); }
    } timer;
    return f();
}

// A by-value or lvalue-reference parameter gets the converted value as an lvalue (so an
// in-place change is visible afterwards); an rvalue-reference parameter gets it moved.
template <class P, class V>
decltype(auto) pass(V& v) {
    if constexpr (std::is_rvalue_reference_v<P>) return std::move(v);
    else return (v);
}

template <class... T>
struct Types {};

template <class Tuple, std::size_t... I>
Json tuple_element_json(const Tuple& values, int index, std::index_sequence<I...>) {
    Json out;
    bool found = false;
    ((static_cast<int>(I) == index ? (out = Conv<std::tuple_element_t<I, Tuple>>::to(std::get<I>(values)), found = true) : false), ...);
    if (!found) throw std::invalid_argument("inPlaceArgument is out of range");
    return out;
}

// Throws an "internal" CaseFailure: the test data doesn't match the signature.
void expect_arity(const Json& args, std::size_t n);

// Describes the exception being handled. Must be called inside a catch block.
CaseFailure current_failure();

// A call about to be made, as the signature describes it. begin_call takes the test's values for
// every parameter, builds those of parameters that aren't passed (first, in order) and returns
// the values the candidate's function takes.
struct CallPlan {
    const Json* passed = nullptr;
    int in_place = -1;             // the answer is this passed argument after the call,
    bool hidden_in_place = false;  // or one that isn't passed (hidden_answer())
    bool returns_node = false;
    bool returns_copy = false;
};
const CallPlan& begin_call(const Json& args, int in_place);
Json hidden_answer();
// Rethrows an api_failure the candidate's code caught.
void check_api();
// A `readbuf` argument (opengrind_kinds.hpp) sets this while it is converted: the call's answer is then
// the text the code wrote into the buffer, not the count it returned. Cleared at the start of each call.
using AnswerHook = std::function<Json(const Json& returned)>;
AnswerHook& answer_hook();
// The answer of a function that returns a node of an argument: "name[i]", or null.
Json node_answer(const void* node);

// Turns the returnsCopy check on while the returned value is encoded.
struct ReturnedCopy {
    explicit ReturnedCopy(bool on);
    ~ReturnedCopy();
};

template <class R, class... P, class Call, std::size_t... I>
Json call_with(Types<R, P...>, Call&& call, const Json& all_args, int all_in_place, std::index_sequence<I...>) {
    const CallPlan& plan = begin_call(all_args, all_in_place);
    const Json& args = *plan.passed;
    expect_arity(args, sizeof...(P));
    std::tuple<Bare<P>...> values{Conv<Bare<P>>::from(args[I])...};
    if constexpr (std::is_void_v<R>) {
        timed([&] { call(pass<P>(std::get<I>(values))...); });
        check_api();
        if (plan.in_place >= 0) return tuple_element_json(values, plan.in_place, std::index_sequence<I...>{});
        if (plan.hidden_in_place) return hidden_answer();
        return Json();
    } else {
        Bare<R> result = timed([&]() -> decltype(auto) { return call(pass<P>(std::get<I>(values))...); });
        check_api();
        if (plan.in_place >= 0) return tuple_element_json(values, plan.in_place, std::index_sequence<I...>{});
        if (plan.hidden_in_place) return hidden_answer();
        if (plan.returns_node) {
            if constexpr (std::is_pointer_v<Bare<R>>) return node_answer(result);
            else throw CaseFailure{"returnsNode needs a method that returns a node", "internal", std::nullopt};
        }
        if (answer_hook()) {
            AnswerHook hook = std::move(answer_hook());
            answer_hook() = nullptr;
            return hook(Conv<Bare<R>>::to(result));
        }
        ReturnedCopy check(plan.returns_copy);
        return Conv<Bare<R>>::to(result);
    }
}

#define OPENGRIND_MEMBER_INVOKE(QUALIFIERS)                                                                     \
    template <class Obj, class C, class R, class... P>                                                     \
    Json invoke(Obj& obj, R (C::*fn)(P...) QUALIFIERS, const Json& args, int in_place) {                     \
        return call_with(Types<R, P...>{}, [&](auto&&... a) -> R { return (obj.*fn)(std::forward<decltype(a)>(a)...); }, \
                         args, in_place, std::index_sequence_for<P...>{});                                   \
    }
OPENGRIND_MEMBER_INVOKE()
OPENGRIND_MEMBER_INVOKE(const)
OPENGRIND_MEMBER_INVOKE(noexcept)
OPENGRIND_MEMBER_INVOKE(const noexcept)
#undef OPENGRIND_MEMBER_INVOKE

// Static member functions.
template <class Obj, class R, class... P>
Json invoke(Obj&, R (*fn)(P...), const Json& args, int in_place) {
    return call_with(Types<R, P...>{}, [&](auto&&... a) -> R { return fn(std::forward<decltype(a)>(a)...); },
                     args, in_place, std::index_sequence_for<P...>{});
}

template <class T>
using Factory = std::function<std::unique_ptr<T>(const Json&)>;

template <class T>
using MethodTable = std::vector<std::pair<std::string, std::function<Json(T&, const Json&)>>>;

// Design tests. A call named after the class makes a new instance; later calls go to the newest.
bool is_class_call(const std::string& op);
// The constructor's values for the parameters it takes, once the others are built.
const Json& begin_constructor(const Json& values);
// The operation's parameters become the call's.
void begin_method(const std::string& op);
// The step's values with each {"from": k} replaced by what call k returned (as encoded); k goes
// into `piped`. Returns `values` itself when nothing is piped, otherwise `holder`.
const Json& piped_values(const Json& values, const Json& outputs, std::size_t step, std::vector<std::size_t>& piped, Json& holder);
// Outputs used as later inputs are reported as null: they differ between correct solutions.
Json without_piped(Json outputs, const std::vector<std::size_t>& piped);

template <class T>
Json run_design(const Json& test, const Factory<T>& make, const MethodTable<T>& methods) {
    const Json& ops = test[0];
    const Json& op_args = test[1];
    Json outputs = Json::array();
    std::vector<std::size_t> piped;
    // Earlier instances live until the test ends, as the only one did before.
    std::vector<std::unique_ptr<T>> instances;
    for (std::size_t step = 0; step < ops.size(); ++step) {
        const std::string& op = ops.items[step].text;
        const Json empty = Json::array();
        Json holder;
        try {
            const Json& values = piped_values(step < op_args.size() ? op_args.items[step] : empty, outputs, step, piped, holder);
            if (step == 0 || is_class_call(op)) {
                instances.push_back(make(begin_constructor(values)));
                check_api();
                outputs.items.push_back(Json());
                continue;
            }
            auto method = std::find_if(methods.begin(), methods.end(), [&](const auto& m) { return m.first == op; });
            if (method == methods.end()) throw CaseFailure{"unknown operation '" + op + "' in the test", "internal", outputs};
            begin_method(op);
            outputs.items.push_back(method->second(*instances.back(), values));
        } catch (...) {
            CaseFailure failure = current_failure();
            if (failure.kind != "internal") failure.message += " [operation " + std::to_string(step) + ": " + op + "]";
            failure.partial = without_piped(outputs, piped);
            throw failure;
        }
    }
    return without_piped(std::move(outputs), piped);
}

// Runs the tests in the spec from argv, one `run_case` call per test.
int run_main(int argc, char** argv, Json (*run_case)(const Json&));

}  // namespace opengrind

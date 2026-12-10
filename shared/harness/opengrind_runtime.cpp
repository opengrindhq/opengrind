// The non-template part of the C++ harness runtime. It is the same for every problem
// and every solution, so the runner compiles it once per toolchain and caches the
// object file (see docs/mac/modules/runner.md, "C++ build cache").
#include "opengrind_runtime.hpp"

#include <cxxabi.h>
#include <fcntl.h>
#include <sys/stat.h>
#include <unistd.h>

#ifdef _WIN32
// Windows (llvm-mingw): descriptors are opened in binary mode, so a "\n" never becomes "\r\n", and there is no
// pread, which seeking and reading stand in for (the capture file is closed right after).
#include <io.h>
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#define OPENGRIND_BINARY O_BINARY
static ssize_t pread(int fd, void* buffer, std::size_t count, off_t offset) {
    if (::lseek(fd, offset, SEEK_SET) < 0) return -1;
    return ::read(fd, buffer, static_cast<unsigned>(count));
}
#else
#define OPENGRIND_BINARY 0
#endif

#ifdef _WIN32
namespace {
// Windows ends a program whose stack ran out with STATUS_STACK_OVERFLOW, which the runner explains as a stack overflow (UBSan has
// no handler for it there). Only a few KB of stack are left when it is raised, and the exception's dispatch, the unhandled-exception
// filter and error reporting all run on them. When they need more (how much varies by machine), they fault past the stack's end
// and the program dies with STATUS_ACCESS_VIOLATION, which reads as a segmentation fault: CI's x64 runners did, now and then. So
// 64 KB is kept back for the handler, and the first handler ends the program at once with the overflow's own code.
LONG CALLBACK end_on_stack_overflow(EXCEPTION_POINTERS* info) {
    if (info->ExceptionRecord->ExceptionCode == EXCEPTION_STACK_OVERFLOW) ::TerminateProcess(::GetCurrentProcess(), EXCEPTION_STACK_OVERFLOW);
    return EXCEPTION_CONTINUE_SEARCH;
}

void report_stack_overflow_reliably() {
    ULONG reserve = 64 * 1024;
    ::SetThreadStackGuarantee(&reserve);
    ::AddVectoredExceptionHandler(1, end_on_stack_overflow);
}
}  // namespace
#endif

namespace opengrind {

// ------------------------------------------------------------------ JSON

namespace {

class Parser {
public:
    explicit Parser(const std::string& text) : s(text) {}

    Json parse() {
        Json v = value();
        space();
        if (pos != s.size()) fail("trailing characters");
        return v;
    }

    // The spec, with its "tests" left as text: each test's [begin, end) in `tests`, read only when that test runs. A test
    // read as values takes about a hundred bytes a value, so a run's large tests read all at once took more memory than
    // the limit the candidate's code is held to (Leaderboard in C++, 23 Nov).
    Json spec(std::vector<std::pair<std::size_t, std::size_t>>& tests) {
        Json out = Json::object();
        space();
        expect('{');
        space();
        if (peek() == '}') ++pos;
        else while (true) {
            space();
            std::string key = string();
            space();
            expect(':');
            if (key == "tests") {
                space();
                expect('[');
                space();
                if (peek() == ']') ++pos;
                else while (true) {
                    space();
                    std::size_t begin = pos;
                    skip();
                    tests.emplace_back(begin, pos);
                    space();
                    if (peek() == ',') { ++pos; continue; }
                    expect(']');
                    break;
                }
                out.fields.emplace_back(std::move(key), Json::array());
            } else {
                out.fields.emplace_back(std::move(key), value());
            }
            space();
            if (peek() == ',') { ++pos; continue; }
            expect('}');
            break;
        }
        space();
        if (pos != s.size()) fail("trailing characters");
        return out;
    }

private:
    const std::string& s;
    std::size_t pos = 0;

    [[noreturn]] void fail(const char* what) {
        throw std::runtime_error("bad JSON at offset " + std::to_string(pos) + ": " + what);
    }
    void space() { while (pos < s.size() && std::isspace(static_cast<unsigned char>(s[pos]))) ++pos; }
    char peek() { return pos < s.size() ? s[pos] : '\0'; }
    void expect(char c) { if (peek() != c) fail("unexpected character"); ++pos; }

    Json value() {
        space();
        switch (peek()) {
            case '{': return object();
            case '[': return array();
            case '"': return Json::of_string(string());
            case 't': literal("true"); return Json::of_bool(true);
            case 'f': literal("false"); return Json::of_bool(false);
            case 'n': literal("null"); return Json();
            default: return number();
        }
    }

    // Steps over one value without building it.
    void skip() {
        space();
        switch (peek()) {
            case '{':
                ++pos;
                space();
                if (peek() == '}') { ++pos; return; }
                while (true) {
                    space();
                    string();
                    space();
                    expect(':');
                    skip();
                    space();
                    if (peek() == ',') { ++pos; continue; }
                    expect('}');
                    return;
                }
            case '[':
                ++pos;
                space();
                if (peek() == ']') { ++pos; return; }
                while (true) {
                    skip();
                    space();
                    if (peek() == ',') { ++pos; continue; }
                    expect(']');
                    return;
                }
            case '"': string(); return;
            case 't': literal("true"); return;
            case 'f': literal("false"); return;
            case 'n': literal("null"); return;
            default: number(); return;
        }
    }

    void literal(const char* word) {
        std::size_t n = std::strlen(word);
        if (s.compare(pos, n, word) != 0) fail("unexpected token");
        pos += n;
    }

    Json object() {
        Json out = Json::object();
        expect('{');
        space();
        if (peek() == '}') { ++pos; return out; }
        while (true) {
            space();
            std::string key = string();
            space();
            expect(':');
            out.fields.emplace_back(std::move(key), value());
            space();
            if (peek() == ',') { ++pos; continue; }
            expect('}');
            return out;
        }
    }

    Json array() {
        Json out = Json::array();
        expect('[');
        space();
        if (peek() == ']') { ++pos; return out; }
        while (true) {
            out.items.push_back(value());
            space();
            if (peek() == ',') { ++pos; continue; }
            expect(']');
            return out;
        }
    }

    static void append_utf8(std::string& out, unsigned code) {
        if (code < 0x80) {
            out += static_cast<char>(code);
        } else if (code < 0x800) {
            out += static_cast<char>(0xC0 | (code >> 6));
            out += static_cast<char>(0x80 | (code & 0x3F));
        } else if (code < 0x10000) {
            out += static_cast<char>(0xE0 | (code >> 12));
            out += static_cast<char>(0x80 | ((code >> 6) & 0x3F));
            out += static_cast<char>(0x80 | (code & 0x3F));
        } else {
            out += static_cast<char>(0xF0 | (code >> 18));
            out += static_cast<char>(0x80 | ((code >> 12) & 0x3F));
            out += static_cast<char>(0x80 | ((code >> 6) & 0x3F));
            out += static_cast<char>(0x80 | (code & 0x3F));
        }
    }

    unsigned hex4() {
        if (pos + 4 > s.size()) fail("bad escape");
        unsigned code = static_cast<unsigned>(std::stoul(s.substr(pos, 4), nullptr, 16));
        pos += 4;
        return code;
    }

    std::string string() {
        expect('"');
        std::string out;
        while (true) {
            if (pos >= s.size()) fail("unterminated string");
            char c = s[pos++];
            if (c == '"') return out;
            if (c != '\\') { out += c; continue; }
            char e = s[pos++];
            switch (e) {
                case 'n': out += '\n'; break;
                case 't': out += '\t'; break;
                case 'r': out += '\r'; break;
                case 'b': out += '\b'; break;
                case 'f': out += '\f'; break;
                case 'u': {
                    unsigned code = hex4();
                    if (code >= 0xD800 && code < 0xDC00 && s.compare(pos, 2, "\\u") == 0) {
                        pos += 2;
                        unsigned low = hex4();
                        code = 0x10000 + ((code - 0xD800) << 10) + (low - 0xDC00);
                    }
                    append_utf8(out, code);
                    break;
                }
                default: out += e;
            }
        }
    }

    Json number() {
        std::size_t begin = pos;
        bool fractional = false;
        while (pos < s.size()) {
            char c = s[pos];
            if (c == '.' || c == 'e' || c == 'E') fractional = true;
            else if (!(c == '-' || c == '+' || std::isdigit(static_cast<unsigned char>(c)))) break;
            ++pos;
        }
        std::string token = s.substr(begin, pos - begin);
        if (token.empty()) fail("unexpected character");
        if (!fractional) {
            errno = 0;
            long long v = std::strtoll(token.c_str(), nullptr, 10);
            if (errno != ERANGE) return Json::of_int(v);
        }
        return Json::of_double(std::strtod(token.c_str(), nullptr));
    }
};

// Shortest text that reads back as the same double, always with a '.' or exponent so
// it stays a double in JSON.
std::string format_double(double d) {
    char buf[40];
    for (int precision = 15; precision <= 17; ++precision) {
        std::snprintf(buf, sizeof buf, "%.*g", precision, d);
        if (std::strtod(buf, nullptr) == d) break;
    }
    std::string out = buf;
    if (out.find_first_of(".eE") == std::string::npos) out += ".0";
    return out;
}

void write_string(std::string& out, const std::string& s) {
    out += '"';
    for (unsigned char c : s) {
        switch (c) {
            case '"': out += "\\\""; break;
            case '\\': out += "\\\\"; break;
            case '\n': out += "\\n"; break;
            case '\r': out += "\\r"; break;
            case '\t': out += "\\t"; break;
            default:
                if (c < 0x20) {
                    char buf[8];
                    std::snprintf(buf, sizeof buf, "\\u%04x", c);
                    out += buf;
                } else {
                    out += static_cast<char>(c);
                }
        }
    }
    out += '"';
}

std::string demangle(const char* name) {
    int status = 0;
    char* text = abi::__cxa_demangle(name, nullptr, nullptr, &status);
    std::string out = status == 0 && text ? text : name;
    std::free(text);
    for (std::size_t at; (at = out.find("std::__1::")) != std::string::npos;) out.erase(at + 5, 5);
    return out;
}

void emit(int fd, const Json& record) {
    std::string line;
    write(line, record);
    line += '\n';
    const char* p = line.data();
    std::size_t left = line.size();
    while (left > 0) {
        ssize_t n = ::write(fd, p, left);
        if (n <= 0) break;
        p += n;
        left -= static_cast<std::size_t>(n);
    }
}

std::string read_capture(int fd, std::size_t limit, bool& truncated) {
    struct stat info {};
    fstat(fd, &info);
    std::size_t size = static_cast<std::size_t>(info.st_size);
    truncated = size > limit;
    std::string out(std::min(size, limit), '\0');
    if (!out.empty()) {
        ssize_t n = pread(fd, out.data(), out.size(), 0);
        out.resize(n > 0 ? static_cast<std::size_t>(n) : 0);
    }
    return out;
}

void flush_all() {
    std::cout.flush();
    std::cerr.flush();
    std::fflush(stdout);
    std::fflush(stderr);
}

}  // namespace

Json parse(const std::string& text) { return Parser(text).parse(); }

void write(std::string& out, const Json& v) {
    switch (v.kind) {
        case Json::Kind::Null: out += "null"; break;
        case Json::Kind::Bool: out += v.boolean ? "true" : "false"; break;
        case Json::Kind::Int: out += std::to_string(v.integer); break;
        case Json::Kind::Double:
            if (std::isnan(v.number)) write_string(out, "NaN");
            else if (std::isinf(v.number)) write_string(out, v.number > 0 ? "Infinity" : "-Infinity");
            else out += format_double(v.number);
            break;
        case Json::Kind::String: write_string(out, v.text); break;
        case Json::Kind::Array:
            out += '[';
            for (std::size_t i = 0; i < v.items.size(); ++i) {
                if (i) out += ',';
                write(out, v.items[i]);
            }
            out += ']';
            break;
        case Json::Kind::Object:
            out += '{';
            for (std::size_t i = 0; i < v.fields.size(); ++i) {
                if (i) out += ',';
                write_string(out, v.fields[i].first);
                out += ':';
                write(out, v.fields[i].second);
            }
            out += '}';
            break;
    }
}

std::string brief(const Json& v) {
    std::string out;
    write(out, v);
    return out.size() > 60 ? out.substr(0, 57) + "..." : out;
}

// ------------------------------------------------------------------ the call being made

namespace {

struct BuiltNodes {
    std::size_t param;  // npos for a value nested inside an argument
    const std::type_info* type;
    std::vector<void*> nodes;
};

constexpr std::size_t kNested = static_cast<std::size_t>(-1);

// Everything the runtime knows about the call in progress. Calls never overlap.
struct CallState {
    Json signature;
    const Json* params = nullptr;  // of the function, or of the design operation being called
    bool returns_node = false;
    bool returns_copy = false;
    CallPlan plan;
    Json stripped;  // the passed arguments, when some parameters aren't passed
    std::vector<std::pair<const Json*, std::size_t>> arguments;  // each argument's value → its parameter
    std::vector<BuiltNodes> built;
    std::function<Json()> hidden_answer;
    std::optional<CaseFailure> api_failure;
    std::unordered_set<const void*> inputs;
    bool checking_copy = false;
};

CallState& state() {
    static CallState s;
    return s;
}

bool is_passed(const Json& param) {
    const Json* passed = param.find("passed");
    return !passed || passed->kind != Json::Kind::Bool || passed->boolean;
}

const std::string& param_name(std::size_t param) {
    static const std::string none;
    const Json* name = state().params->items[param].find("name");
    return name ? name->text : none;
}

std::map<std::string, HiddenBuilder>& hidden_types() {
    static std::map<std::string, HiddenBuilder> types{{"ListNode", hidden_value<ListNode*>()}, {"TreeNode", hidden_value<TreeNode*>()}};
    return types;
}

const Json* field(const Json* object, const char* key) { return object ? object->find(key) : nullptr; }

bool flag(const Json* object, const char* key) {
    const Json* value = field(object, key);
    return value && value->kind == Json::Kind::Bool && value->boolean;
}

}  // namespace

void bad_test_data(const std::string& what) { throw CaseFailure{"test data: " + what, "internal", std::nullopt}; }

bool register_hidden(const std::string& type, HiddenBuilder build) {
    hidden_types()[type] = std::move(build);
    return true;
}

const CallPlan& begin_call(const Json& args, int in_place) {
    CallState& c = state();
    c.arguments.clear();
    c.built.clear();
    c.hidden_answer = nullptr;
    answer_hook() = nullptr;
    c.stripped = Json();
    c.plan = CallPlan{&args, in_place, false, c.returns_node, c.returns_copy};
    if (!c.params) return c.plan;
    const auto& params = c.params->items;
    expect_arity(args, params.size());
    if (std::all_of(params.begin(), params.end(), is_passed)) {
        for (std::size_t i = 0; i < params.size(); ++i) c.arguments.emplace_back(&args.items[i], i);
        return c.plan;
    }
    // Some aren't passed: they are built first, in order, then the passed ones as the function converts them.
    c.stripped = Json::array();
    std::vector<std::size_t> passed;
    for (std::size_t i = 0; i < params.size(); ++i) {
        if (!is_passed(params[i])) continue;
        c.stripped.items.push_back(args.items[i]);
        passed.push_back(i);
    }
    for (std::size_t k = 0; k < passed.size(); ++k) c.arguments.emplace_back(&c.stripped.items[k], passed[k]);
    for (std::size_t i = 0; i < params.size(); ++i)
        if (!is_passed(params[i])) c.arguments.emplace_back(&args.items[i], i);
    c.plan.passed = &c.stripped;
    auto at = std::find(passed.begin(), passed.end(), static_cast<std::size_t>(in_place));
    c.plan.in_place = in_place >= 0 && at != passed.end() ? static_cast<int>(at - passed.begin()) : -1;
    for (std::size_t i = 0; i < params.size(); ++i) {
        if (is_passed(params[i])) continue;
        const Json* type = params[i].find("type");
        auto builder = hidden_types().find(type ? type->text : "");
        if (builder == hidden_types().end()) bad_test_data("a parameter of type " + brief(type ? *type : Json()) + " has to be passed");
        std::function<Json()> answer = builder->second(args.items[i], params[i]);
        if (static_cast<int>(i) == in_place) {
            c.hidden_answer = std::move(answer);
            c.plan.hidden_in_place = true;
        }
    }
    return c.plan;
}

Json hidden_answer() { return state().hidden_answer(); }

AnswerHook& answer_hook() {
    static AnswerHook hook;
    return hook;
}

const Json* parameter_of(const Json& value) {
    const CallState& c = state();
    for (const auto& [argument, param] : c.arguments)
        if (argument == &value) return &c.params->items[param];
    return nullptr;
}

long long max_calls(const Json& value) {
    const Json* limit = field(parameter_of(value), "maxCalls");
    return limit && limit->kind == Json::Kind::Int ? limit->integer : -1;
}

void built(const Json& value, const std::type_info& type, std::vector<void*> nodes) {
    CallState& c = state();
    std::size_t param = kNested;
    for (const auto& [argument, index] : c.arguments)
        if (argument == &value) param = index;
    c.built.push_back({param, &type, std::move(nodes)});
}

void* node_ref(const Json& ref, const std::type_info& type) {
    const CallState& c = state();
    const std::string& text = ref.text;
    std::size_t open = text.find('[');
    if (ref.kind == Json::Kind::String && open != std::string::npos && open + 1 < text.size() && text.back() == ']') {
        std::string name = text.substr(0, open), digits = text.substr(open + 1, text.size() - open - 2);
        if (!digits.empty() && digits.size() < 10 && std::all_of(digits.begin(), digits.end(), [](char d) { return d >= '0' && d <= '9'; })) {
            std::size_t index = std::stoul(digits);
            for (const auto& b : c.built)
                if (b.param != kNested && param_name(b.param) == name && *b.type == type && index < b.nodes.size() && b.nodes[index])
                    return b.nodes[index];
        }
    }
    bad_test_data((ref.kind == Json::Kind::String ? text : brief(ref)) + " is not a node");
}

std::size_t record_position(const Json& position, std::size_t count) {
    if (position.kind != Json::Kind::Int || position.integer < 0 || static_cast<unsigned long long>(position.integer) >= count)
        bad_test_data("position " + brief(position) + " is not one of the " + std::to_string(count) + " records");
    return static_cast<std::size_t>(position.integer);
}

Json node_answer(const void* node) {
    if (!node) return Json();
    const CallState& c = state();
    for (std::size_t param = 0; c.params && param < c.params->items.size(); ++param)
        for (const auto& b : c.built) {
            if (b.param != param) continue;
            auto at = std::find(b.nodes.begin(), b.nodes.end(), node);
            if (at != b.nodes.end()) return Json::of_string(param_name(param) + "[" + std::to_string(at - b.nodes.begin()) + "]");
        }
    return Json::of_string("a node that isn't in the input");
}

ReturnedCopy::ReturnedCopy(bool on) {
    CallState& c = state();
    if (!on) return;
    c.inputs.clear();
    for (const auto& b : c.built)
        for (void* node : b.nodes)
            if (node) c.inputs.insert(node);
    c.checking_copy = true;
}

ReturnedCopy::~ReturnedCopy() { state().checking_copy = false; }

const std::unordered_set<const void*>* input_nodes() {
    const CallState& c = state();
    return c.checking_copy ? &c.inputs : nullptr;
}

void returned_input_node() {
    throw CaseFailure{"returned a node of the input; the answer must be new nodes", "exception", std::nullopt};
}

// The first per test is the one reported.
void api_failure(const std::string& message) {
    CallState& c = state();
    if (!c.api_failure) c.api_failure = CaseFailure{message, "exception", std::nullopt};
    throw *c.api_failure;
}

void check_api() {
    const CallState& c = state();
    if (c.api_failure) throw *c.api_failure;
}

// ------------------------------------------------------------------ design tests

bool is_class_call(const std::string& op) {
    const Json* name = field(state().signature.find("design"), "className");
    return name && name->text == op;
}

const Json& begin_constructor(const Json& values) {
    CallState& c = state();
    c.params = field(c.signature.find("design"), "constructor");
    c.returns_node = c.returns_copy = false;
    return *begin_call(values, -1).passed;
}

void begin_method(const std::string& op) {
    CallState& c = state();
    c.params = nullptr;
    c.returns_node = c.returns_copy = false;
    answer_hook() = nullptr;
    const Json* methods = field(c.signature.find("design"), "methods");
    for (std::size_t i = 0; methods && i < methods->items.size(); ++i) {
        const Json* name = methods->items[i].find("name");
        if (name && name->text == op) c.params = methods->items[i].find("params");
    }
}

const Json& piped_values(const Json& values, const Json& outputs, std::size_t step, std::vector<std::size_t>& piped, Json& holder) {
    auto is_pipe = [](const Json& v) { return v.kind == Json::Kind::Object && v.fields.size() == 1 && v.fields[0].first == "from"; };
    if (values.kind != Json::Kind::Array || std::none_of(values.items.begin(), values.items.end(), is_pipe)) return values;
    holder = values;
    for (auto& item : holder.items) {
        if (!is_pipe(item)) continue;
        const Json& from = item.fields[0].second;
        if (from.kind != Json::Kind::Int || from.integer < 0 || static_cast<std::size_t>(from.integer) >= step)
            bad_test_data("{\"from\": " + brief(from) + "} in operation " + std::to_string(step) + " doesn't name an earlier call");
        std::size_t k = static_cast<std::size_t>(from.integer);
        piped.push_back(k);
        Json output = outputs.items[k];
        item = std::move(output);
    }
    return holder;
}

Json without_piped(Json outputs, const std::vector<std::size_t>& piped) {
    for (std::size_t k : piped)
        if (k < outputs.items.size()) outputs.items[k] = Json();
    return outputs;
}

// ------------------------------------------------------------------ linked lists and trees

// A list as its values, or {"values": [...], "tailTo": "name[i]"}: the last node's next is that node
// (of this list, a cycle, or of an earlier argument, a shared tail). Or a reference to a node.
ListNode* Conv<ListNode*>::from(const Json& j) {
    if (j.kind == Json::Kind::Null) return nullptr;
    if (j.kind == Json::Kind::String) return node_at<ListNode>(j);
    const Json* values = &j;
    const Json* tail_to = nullptr;
    if (j.kind == Json::Kind::Object) {
        values = j.find("values");
        tail_to = j.find("tailTo");
        if (!values || values->kind != Json::Kind::Array || values->items.empty() || !tail_to)
            bad_test_data("a linked list given as an object needs non-empty \"values\" and a \"tailTo\"");
    }
    if (values->kind != Json::Kind::Array) throw std::invalid_argument("expected an array for a linked list, got " + brief(j));
    ListNode dummy;
    ListNode* tail = &dummy;
    std::vector<void*> nodes;
    nodes.reserve(values->items.size());
    for (const auto& item : values->items) {
        tail->next = new ListNode(Conv<int>::from(item));
        tail = tail->next;
        nodes.push_back(tail);
    }
    built(j, typeid(ListNode), std::move(nodes));
    if (tail_to) tail->next = node_at<ListNode>(*tail_to);
    return dummy.next;
}

Json Conv<ListNode*>::to(const ListNode* node) {
    Json out = Json::array();
    NewNodes fresh;
    for (; node; node = node->next) {
        if (out.items.size() >= kMaxNodes) throw std::length_error("the returned linked list has more than 1,000,000 nodes (is there a cycle?)");
        fresh.check(node);
        out.items.push_back(Json::of_int(node->val));
    }
    return out;
}

TreeNode* Conv<TreeNode*>::from(const Json& j) {
    if (j.kind == Json::Kind::Null) return nullptr;
    if (j.kind == Json::Kind::String) return node_at<TreeNode>(j);
    if (j.kind != Json::Kind::Array) throw std::invalid_argument("expected a level-order array for a tree, got " + brief(j));
    const auto& v = j.items;
    std::vector<void*> nodes(v.size(), nullptr);  // by level-order index, as references name them
    if (v.empty() || v[0].kind == Json::Kind::Null) {
        built(j, typeid(TreeNode), std::move(nodes));
        return nullptr;
    }
    TreeNode* root = new TreeNode(Conv<int>::from(v[0]));
    nodes[0] = root;
    std::vector<TreeNode*> queue{root};
    std::size_t front = 0, i = 1;
    while (front < queue.size() && i < v.size()) {
        TreeNode* node = queue[front++];
        if (i < v.size() && v[i].kind != Json::Kind::Null) {
            node->left = new TreeNode(Conv<int>::from(v[i]));
            queue.push_back(node->left);
            nodes[i] = node->left;
        }
        ++i;
        if (i < v.size() && v[i].kind != Json::Kind::Null) {
            node->right = new TreeNode(Conv<int>::from(v[i]));
            queue.push_back(node->right);
            nodes[i] = node->right;
        }
        ++i;
    }
    built(j, typeid(TreeNode), std::move(nodes));
    return root;
}

Json Conv<TreeNode*>::to(const TreeNode* root) {
    Json out = Json::array();
    if (!root) return out;
    NewNodes fresh;
    std::vector<const TreeNode*> queue{root};
    for (std::size_t front = 0; front < queue.size(); ++front) {
        const TreeNode* node = queue[front];
        if (!node) {
            out.items.push_back(Json());
            continue;
        }
        if (queue.size() > 2 * kMaxNodes) throw std::length_error("the returned tree has more than 1,000,000 nodes (is there a cycle?)");
        fresh.check(node);
        out.items.push_back(Json::of_int(node->val));
        queue.push_back(node->left);
        queue.push_back(node->right);
    }
    while (!out.items.empty() && out.items.back().kind == Json::Kind::Null) out.items.pop_back();
    return out;
}

// ------------------------------------------------------------------ calling and failures

double& call_ms() {
    static double ms = 0;
    return ms;
}

void expect_arity(const Json& args, std::size_t n) {
    if (args.kind != Json::Kind::Array || args.size() != n)
        throw CaseFailure{"the test passes " + std::to_string(args.size()) + " arguments but the method takes " + std::to_string(n),
                          "internal", std::nullopt};
}

CaseFailure current_failure() {
    try {
        throw;
    } catch (const CaseFailure& failure) {
        return failure;
    } catch (...) {
        // A limit the code went over is the reason, whatever it threw after catching that.
        if (state().api_failure) return *state().api_failure;
    }
    try {
        throw;
    } catch (const std::bad_alloc& e) {
        return {"std::bad_alloc: " + std::string(e.what()), "memory", std::nullopt};
    } catch (const std::exception& e) {
        return {demangle(typeid(e).name()) + ": " + e.what(), "exception", std::nullopt};
    } catch (const std::string& s) {
        return {"exception of type std::string: " + s, "exception", std::nullopt};
    } catch (const char* s) {
        return {std::string("exception of type const char*: ") + s, "exception", std::nullopt};
    } catch (...) {
        std::type_info* type = abi::__cxa_current_exception_type();
        return {"exception of type " + (type ? demangle(type->name()) : std::string("unknown")), "exception", std::nullopt};
    }
}

// ------------------------------------------------------------------ main loop

int run_main(int argc, char** argv, Json (*run_case)(const Json&)) {
    if (argc < 4) return 2;
#ifdef _WIN32
    report_stack_overflow_reliably();
#endif
    std::FILE* specFile = std::fopen(argv[1], "rb");
    if (!specFile) return 3;
    std::string specText;
    char chunk[65536];
    for (std::size_t n; (n = std::fread(chunk, 1, sizeof chunk, specFile)) > 0;) specText.append(chunk, n);
    std::fclose(specFile);
    std::vector<std::pair<std::size_t, std::size_t>> tests;
    Json spec = Parser(specText).spec(tests);
    CallState& call = state();
    if (const Json* signature = spec.find("signature")) call.signature = *signature;
    if (const Json* function = call.signature.find("function")) {
        call.params = function->find("params");
        call.returns_node = flag(function, "returnsNode");
        call.returns_copy = flag(function, "returnsCopy");
    }
    const Json* limitField = spec.find("outputLimit");
    std::size_t limit = limitField ? static_cast<std::size_t>(limitField->integer) : 8192;
    int results = ::open(argv[2], O_WRONLY | O_CREAT | O_APPEND | OPENGRIND_BINARY, 0644);
    std::size_t start = std::strtoul(argv[3], nullptr, 10);

    // Unbuffered, so the candidate's prints survive a crash in the middle of a test.
    std::setvbuf(stdout, nullptr, _IONBF, 0);
    std::cout << std::unitbuf;
    int savedOut = ::dup(1);
    int savedErr = ::dup(2);

    for (std::size_t index = start; index < tests.size(); ++index) {
        emit(results, Json::object().set("event", Json::of_string("start")).set("index", Json::of_int(static_cast<long long>(index))));
        int capture = ::open("case_out.txt", O_RDWR | O_CREAT | O_TRUNC | OPENGRIND_BINARY, 0644);
        flush_all();
        ::dup2(capture, 1);
        ::dup2(capture, 2);
        call_ms() = 0;
        call.api_failure.reset();

        Json record = Json::object();
        record.set("event", Json::of_string("case")).set("index", Json::of_int(static_cast<long long>(index)));
        try {
            Json input = parse(specText.substr(tests[index].first, tests[index].second - tests[index].first));
            Json actual = run_case(input);
            record.set("ok", Json::of_bool(true)).set("actual", std::move(actual)).set("ms", Json::of_double(call_ms()));
        } catch (...) {
            CaseFailure failure = current_failure();
            record.set("ok", Json::of_bool(false)).set("error", Json::of_string(failure.message)).set("kind", Json::of_string(failure.kind));
            if (failure.partial) record.set("actual", *failure.partial);
        }

        flush_all();
        std::cout.clear();
        std::cerr.clear();
        ::dup2(savedOut, 1);
        ::dup2(savedErr, 2);
        bool truncated = false;
        std::string printed = read_capture(capture, limit, truncated);
        ::close(capture);
        record.set("stdout", Json::of_string(printed)).set("truncated", Json::of_bool(truncated));
        emit(results, record);
    }
    emit(results, Json::object().set("event", Json::of_string("done")));
    // Skip static destructors: the candidate's globals must not crash or stall the exit.
    std::_Exit(0);
}

}  // namespace opengrind

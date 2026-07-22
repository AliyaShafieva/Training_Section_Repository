--
-- PostgreSQL database dump
--

-- Dumped from database version 17.2
-- Dumped by pg_dump version 17.2

-- Started on 2026-07-22 14:32:18

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 224 (class 1259 OID 33516)
-- Name: Images; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Images" (
    "ID" integer NOT NULL,
    "Resolution" character varying,
    "NameImage" character varying
);


ALTER TABLE public."Images" OWNER TO postgres;

--
-- TOC entry 223 (class 1259 OID 33515)
-- Name: Additional_Parameters_ID_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Additional_Parameters_ID_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Additional_Parameters_ID_seq" OWNER TO postgres;

--
-- TOC entry 4885 (class 0 OID 0)
-- Dependencies: 223
-- Name: Additional_Parameters_ID_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Additional_Parameters_ID_seq" OWNED BY public."Images"."ID";


--
-- TOC entry 226 (class 1259 OID 33525)
-- Name: InteractiveDetails; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."InteractiveDetails" (
    "ID" integer NOT NULL,
    "ID_StepTraining" integer,
    "ID_Image" integer
);


ALTER TABLE public."InteractiveDetails" OWNER TO postgres;

--
-- TOC entry 220 (class 1259 OID 17094)
-- Name: TrainingsSteps; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."TrainingsSteps" (
    "ID" integer NOT NULL,
    "ID_Training" integer,
    "Step" integer,
    "Darken_overlay" character varying
);


ALTER TABLE public."TrainingsSteps" OWNER TO postgres;

--
-- TOC entry 219 (class 1259 OID 17093)
-- Name: InteractiveDetails_ID_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."InteractiveDetails_ID_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."InteractiveDetails_ID_seq" OWNER TO postgres;

--
-- TOC entry 4886 (class 0 OID 0)
-- Dependencies: 219
-- Name: InteractiveDetails_ID_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."InteractiveDetails_ID_seq" OWNED BY public."TrainingsSteps"."ID";


--
-- TOC entry 222 (class 1259 OID 17109)
-- Name: Parameters; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Parameters" (
    "ID" integer NOT NULL,
    "Element" character varying,
    "Coordinates_Y" integer,
    "Coordinates_X" integer,
    "Width" integer,
    "Height" integer,
    "Radius" integer,
    "Colour" character varying,
    "Font_Size" integer,
    "Link" character varying,
    "Value" character varying,
    "ID_StepTraining" integer,
    "Opacity" integer,
    "Border" integer,
    "Border_Colour" character varying,
    "Options" character varying,
    "Tail_Position" character varying
);


ALTER TABLE public."Parameters" OWNER TO postgres;

--
-- TOC entry 221 (class 1259 OID 17108)
-- Name: Parameters_ID_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Parameters_ID_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Parameters_ID_seq" OWNER TO postgres;

--
-- TOC entry 4887 (class 0 OID 0)
-- Dependencies: 221
-- Name: Parameters_ID_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Parameters_ID_seq" OWNED BY public."Parameters"."ID";


--
-- TOC entry 225 (class 1259 OID 33524)
-- Name: TrainingParameters_ID_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."TrainingParameters_ID_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."TrainingParameters_ID_seq" OWNER TO postgres;

--
-- TOC entry 4888 (class 0 OID 0)
-- Dependencies: 225
-- Name: TrainingParameters_ID_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."TrainingParameters_ID_seq" OWNED BY public."InteractiveDetails"."ID";


--
-- TOC entry 218 (class 1259 OID 17032)
-- Name: Trainings; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Trainings" (
    "ID" integer NOT NULL,
    "TrainingName" character varying
);


ALTER TABLE public."Trainings" OWNER TO postgres;

--
-- TOC entry 217 (class 1259 OID 17031)
-- Name: TrainingsList_ID_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."TrainingsList_ID_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."TrainingsList_ID_seq" OWNER TO postgres;

--
-- TOC entry 4889 (class 0 OID 0)
-- Dependencies: 217
-- Name: TrainingsList_ID_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."TrainingsList_ID_seq" OWNED BY public."Trainings"."ID";


--
-- TOC entry 4719 (class 2604 OID 33519)
-- Name: Images ID; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Images" ALTER COLUMN "ID" SET DEFAULT nextval('public."Additional_Parameters_ID_seq"'::regclass);


--
-- TOC entry 4720 (class 2604 OID 33528)
-- Name: InteractiveDetails ID; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."InteractiveDetails" ALTER COLUMN "ID" SET DEFAULT nextval('public."TrainingParameters_ID_seq"'::regclass);


--
-- TOC entry 4718 (class 2604 OID 17112)
-- Name: Parameters ID; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Parameters" ALTER COLUMN "ID" SET DEFAULT nextval('public."Parameters_ID_seq"'::regclass);


--
-- TOC entry 4716 (class 2604 OID 17035)
-- Name: Trainings ID; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Trainings" ALTER COLUMN "ID" SET DEFAULT nextval('public."TrainingsList_ID_seq"'::regclass);


--
-- TOC entry 4717 (class 2604 OID 17097)
-- Name: TrainingsSteps ID; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TrainingsSteps" ALTER COLUMN "ID" SET DEFAULT nextval('public."InteractiveDetails_ID_seq"'::regclass);


--
-- TOC entry 4728 (class 2606 OID 33523)
-- Name: Images Additional_Parameters_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Images"
    ADD CONSTRAINT "Additional_Parameters_pkey" PRIMARY KEY ("ID");


--
-- TOC entry 4724 (class 2606 OID 17101)
-- Name: TrainingsSteps InteractiveDetails_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TrainingsSteps"
    ADD CONSTRAINT "InteractiveDetails_pkey" PRIMARY KEY ("ID");


--
-- TOC entry 4726 (class 2606 OID 17116)
-- Name: Parameters Parameters_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Parameters"
    ADD CONSTRAINT "Parameters_pkey" PRIMARY KEY ("ID");


--
-- TOC entry 4730 (class 2606 OID 33532)
-- Name: InteractiveDetails TrainingParameters_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."InteractiveDetails"
    ADD CONSTRAINT "TrainingParameters_pkey" PRIMARY KEY ("ID");


--
-- TOC entry 4722 (class 2606 OID 17055)
-- Name: Trainings TrainingsList_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Trainings"
    ADD CONSTRAINT "TrainingsList_pkey" PRIMARY KEY ("ID");


--
-- TOC entry 4732 (class 2606 OID 25309)
-- Name: Parameters For_ID_InteractiveDetails; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Parameters"
    ADD CONSTRAINT "For_ID_InteractiveDetails" FOREIGN KEY ("ID_StepTraining") REFERENCES public."TrainingsSteps"("ID") NOT VALID;


--
-- TOC entry 4733 (class 2606 OID 33538)
-- Name: InteractiveDetails For_Image; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."InteractiveDetails"
    ADD CONSTRAINT "For_Image" FOREIGN KEY ("ID_Image") REFERENCES public."Images"("ID") NOT VALID;


--
-- TOC entry 4734 (class 2606 OID 33533)
-- Name: InteractiveDetails For_StepTraining; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."InteractiveDetails"
    ADD CONSTRAINT "For_StepTraining" FOREIGN KEY ("ID_StepTraining") REFERENCES public."TrainingsSteps"("ID") NOT VALID;


--
-- TOC entry 4731 (class 2606 OID 33543)
-- Name: TrainingsSteps For_Training; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TrainingsSteps"
    ADD CONSTRAINT "For_Training" FOREIGN KEY ("ID_Training") REFERENCES public."Trainings"("ID") ON UPDATE CASCADE ON DELETE CASCADE NOT VALID;


-- Completed on 2026-07-22 14:32:18

--
-- PostgreSQL database dump complete
--

